import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { Cargo, CargoRequest, Empresa, NOMES_FATORES } from '../../core/models';
import { NotificacaoService } from '../../core/notificacao.service';
import { BadgeAtivo, BadgePerfil } from '../../shared/badges';
import { ConfirmacaoService } from '../../shared/confirmacao';
import { Modal } from '../../shared/modal';

type ChaveIdeal = 'idealD' | 'idealI' | 'idealS' | 'idealC';

/** Pontos de partida comuns para não começar o perfil ideal do zero. */
const MODELOS: { nome: string; valores: Record<ChaveIdeal, number> }[] = [
  { nome: 'Liderança / gestão', valores: { idealD: 85, idealI: 60, idealS: 35, idealC: 45 } },
  { nome: 'Vendas / relacionamento', valores: { idealD: 60, idealI: 85, idealS: 40, idealC: 30 } },
  { nome: 'Atendimento / suporte', valores: { idealD: 30, idealI: 60, idealS: 85, idealC: 50 } },
  { nome: 'Análise / qualidade', valores: { idealD: 35, idealI: 30, idealS: 55, idealC: 90 } },
];

@Component({
  selector: 'app-cargos',
  imports: [FormsModule, RouterLink, Modal, BadgeAtivo, BadgePerfil],
  styles: `
    .mini { display: grid; grid-template-columns: repeat(4, 1fr); gap: 2px; width: 5.5rem; height: 1.6rem; align-items: end; }
    .mini span { background: var(--cor); border-radius: 2px 2px 0 0; }
    .form-range::-webkit-slider-thumb { background: var(--cor); }
    .form-range::-moz-range-thumb { background: var(--cor); }
  `,
  template: `
    <div class="d-flex justify-content-between align-items-center mb-3 gap-2 flex-wrap">
      <h1 class="pagina-titulo">Cargos e perfil ideal</h1>
      <button class="btn btn-primary btn-sm" (click)="abrir()"><i class="bi bi-plus-lg"></i> Novo cargo</button>
    </div>
    <p class="text-body-secondary small">
      Defina o perfil DISC desejado para cada cargo ou vaga. O sistema mostra a aderência de cada candidato e colaborador avaliado.
    </p>

    <div class="card mb-3"><div class="card-body row g-2">
      <div class="col-12 col-md-4"><input class="form-control form-control-sm" placeholder="Buscar cargo" [(ngModel)]="busca" (ngModelChange)="buscarComAtraso()" /></div>
      <div class="col-8 col-md-4">
        <select class="form-select form-select-sm" [(ngModel)]="filtroEmpresa" (ngModelChange)="carregar()">
          <option value="">Todas as empresas</option>
          @for (e of empresas(); track e.id) { <option [value]="e.id">{{ e.nome }}</option> }
        </select>
      </div>
      <div class="col-4 col-md-2">
        <select class="form-select form-select-sm" [(ngModel)]="filtroAtivo" (ngModelChange)="carregar()">
          <option value="true">Ativos</option><option value="false">Inativos</option><option value="">Todos</option>
        </select>
      </div>
    </div></div>

    <div class="card"><div class="card-body">
      <div class="table-responsive">
        <table class="table table-hover align-middle mb-0">
          <thead><tr><th>Cargo</th><th class="d-none d-md-table-cell">Empresa</th><th>Perfil</th><th class="d-none d-sm-table-cell">Status</th><th class="text-end">Ações</th></tr></thead>
          <tbody>
            @for (c of itens(); track c.id) {
              <tr>
                <td>
                  <a class="fw-semibold" [routerLink]="[c.id]">{{ c.nome }}</a>
                  @if (c.descricao) { <div class="small text-body-secondary text-truncate d-none d-sm-block" style="max-width: 22rem">{{ c.descricao }}</div> }
                </td>
                <td class="d-none d-md-table-cell">{{ c.empresaNome || 'Todas' }}</td>
                <td>
                  <div class="d-flex align-items-center gap-2">
                    <app-badge-perfil [perfil]="c.perfilIdeal" />
                    <div class="mini d-none d-sm-grid" [title]="'D ' + c.idealD + ' · I ' + c.idealI + ' · S ' + c.idealS + ' · C ' + c.idealC">
                      <span class="fator-D" [style.height.%]="c.idealD"></span><span class="fator-I" [style.height.%]="c.idealI"></span>
                      <span class="fator-S" [style.height.%]="c.idealS"></span><span class="fator-C" [style.height.%]="c.idealC"></span>
                    </div>
                  </div>
                </td>
                <td class="d-none d-sm-table-cell"><app-badge-ativo [ativo]="c.ativo" /></td>
                <td class="text-end"><div class="acoes">
                  <a class="btn btn-sm btn-outline-primary btn-icone me-1" title="Ver aderência" [routerLink]="[c.id]"><i class="bi bi-bar-chart-line"></i></a>
                  <button class="btn btn-sm btn-primary btn-icone me-1" title="Editar" (click)="abrir(c)"><i class="bi bi-pencil"></i></button>
                  <button class="btn btn-sm btn-icone" [class]="c.ativo ? 'btn-danger' : 'btn-success'" [title]="c.ativo ? 'Inativar' : 'Ativar'" (click)="alternar(c)"><i class="bi" [class]="c.ativo ? 'bi-slash-circle' : 'bi-check-circle'"></i></button>
                </div></td>
              </tr>
            } @empty { <tr><td colspan="5" class="text-center text-body-secondary py-4">Nenhum cargo cadastrado.</td></tr> }
          </tbody>
        </table>
      </div>
    </div></div>

    <app-modal [aberto]="aberto()" [titulo]="editId ? 'Editar cargo' : 'Novo cargo'" (fechar)="aberto.set(false)">
      <form #f="ngForm" (ngSubmit)="salvar()" class="d-contents">
        <div class="modal-body">
          <label class="form-label small" for="nome">Nome do cargo *</label>
          <input id="nome" name="nome" class="form-control mb-3" [(ngModel)]="form.nome" required maxlength="100" placeholder="Ex.: Vendedor externo" />

          <label class="form-label small" for="empresa">Empresa</label>
          <select id="empresa" name="empresa" class="form-select mb-3" [(ngModel)]="form.empresaId">
            <option [ngValue]="null">Todas as empresas</option>
            @for (e of empresasAtivas(); track e.id) { <option [ngValue]="e.id">{{ e.nome }}</option> }
          </select>

          <label class="form-label small" for="descricao">Descrição</label>
          <textarea id="descricao" name="descricao" class="form-control mb-3" rows="2" maxlength="500" [(ngModel)]="form.descricao"></textarea>

          <div class="d-flex justify-content-between align-items-center mb-2 flex-wrap gap-2">
            <span class="form-label small mb-0">Perfil ideal (intensidade de 0 a 100)</span>
            <select class="form-select form-select-sm w-auto" aria-label="Usar um modelo" (change)="aplicarModelo($any($event.target).value); $any($event.target).value = ''">
              <option value="">Usar um modelo…</option>
              @for (m of modelos; track m.nome) { <option [value]="m.nome">{{ m.nome }}</option> }
            </select>
          </div>
          @for (fator of fatores; track fator.chave) {
            <div class="fator-{{ fator.letra }} mb-2">
              <div class="d-flex justify-content-between small">
                <label [for]="fator.chave"><span class="badge-perfil me-2" style="min-width: 1.8rem">{{ fator.letra }}</span>{{ fator.nome }}</label>
                <strong>{{ form[fator.chave] }}</strong>
              </div>
              <input type="range" class="form-range" min="0" max="100" step="5" [id]="fator.chave" [name]="fator.chave" [(ngModel)]="form[fator.chave]" />
            </div>
          }
          <small class="text-body-secondary">50 é intensidade média. Use valores altos para o que o cargo exige e baixos para o que atrapalha.</small>
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-outline-secondary" (click)="aberto.set(false)">Cancelar</button>
          <button class="btn btn-primary" [disabled]="f.invalid">Salvar</button>
        </div>
      </form>
    </app-modal>
  `,
})
export class Cargos {
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  private confirmacao = inject(ConfirmacaoService);
  protected readonly modelos = MODELOS;
  protected readonly fatores = (['D', 'I', 'S', 'C'] as const).map((letra) => ({
    letra, nome: NOMES_FATORES[letra], chave: `ideal${letra}` as ChaveIdeal,
  }));
  protected itens = signal<Cargo[]>([]);
  protected empresas = signal<Empresa[]>([]);
  protected empresasAtivas = computed(() => this.empresas().filter((e) => e.ativo));
  protected busca = '';
  protected filtroEmpresa = '';
  protected filtroAtivo = 'true';
  protected aberto = signal(false);
  protected editId: string | null = null;
  protected form: CargoRequest = this.vazio();
  private timer?: ReturnType<typeof setTimeout>;

  constructor() {
    this.api.empresas().subscribe((e) => this.empresas.set(e));
    this.carregar();
  }

  private vazio(): CargoRequest {
    return { empresaId: null, nome: '', descricao: null, idealD: 50, idealI: 50, idealS: 50, idealC: 50 };
  }

  carregar() {
    this.api.cargos({ busca: this.busca, empresaId: this.filtroEmpresa, ativo: this.filtroAtivo })
      .subscribe({ next: (c) => this.itens.set(c), error: (e) => this.notificacao.erro(e) });
  }

  buscarComAtraso() { clearTimeout(this.timer); this.timer = setTimeout(() => this.carregar(), 350); }

  abrir(c?: Cargo) {
    this.editId = c?.id ?? null;
    this.form = c
      ? { empresaId: c.empresaId ?? null, nome: c.nome, descricao: c.descricao ?? null, idealD: c.idealD, idealI: c.idealI, idealS: c.idealS, idealC: c.idealC }
      : { ...this.vazio(), empresaId: this.filtroEmpresa || null };
    this.aberto.set(true);
  }

  aplicarModelo(nome: string) {
    const modelo = MODELOS.find((m) => m.nome === nome);
    if (modelo) this.form = { ...this.form, ...modelo.valores };
  }

  salvar() {
    const dados: CargoRequest = { ...this.form, idealD: +this.form.idealD, idealI: +this.form.idealI, idealS: +this.form.idealS, idealC: +this.form.idealC };
    const req = this.editId ? this.api.atualizarCargo(this.editId, dados) : this.api.criarCargo(dados);
    req.subscribe({
      next: () => { this.notificacao.sucesso('Cargo salvo.'); this.aberto.set(false); this.carregar(); },
      error: (e) => this.notificacao.erro(e),
    });
  }

  async alternar(c: Cargo) {
    if (c.ativo && !(await this.confirmacao.perguntar(`Inativar o cargo ${c.nome}?`, { botao: 'Inativar', perigo: true }))) return;
    this.api.statusCargo(c.id, !c.ativo).subscribe({ next: () => this.carregar(), error: (x) => this.notificacao.erro(x) });
  }
}
