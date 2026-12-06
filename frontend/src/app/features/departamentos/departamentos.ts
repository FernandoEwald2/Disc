import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { Departamento, Empresa } from '../../core/models';
import { NotificacaoService } from '../../core/notificacao.service';
import { BadgeAtivo } from '../../shared/badges';
import { ConfirmacaoService } from '../../shared/confirmacao';
import { Modal } from '../../shared/modal';

@Component({
  selector: 'app-departamentos',
  imports: [FormsModule, Modal, BadgeAtivo],
  template: `
    <div class="d-flex justify-content-between align-items-center mb-3 gap-2 flex-wrap">
      <h1 class="pagina-titulo">Departamentos</h1>
      <button class="btn btn-primary btn-sm" (click)="abrir()" [disabled]="empresasAtivas().length === 0"><i class="bi bi-plus-lg"></i> Novo departamento</button>
    </div>
    @if (empresasAtivas().length === 0) {
      <div class="alert alert-warning">Cadastre uma empresa antes de criar departamentos.</div>
    }
    <div class="card mb-3"><div class="card-body row g-2">
      <div class="col-12 col-md-4"><input class="form-control form-control-sm" placeholder="Buscar departamento" [(ngModel)]="busca" (ngModelChange)="buscarComAtraso()" /></div>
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
        <table class="table table-hover mb-0">
          <thead><tr><th>Departamento</th><th>Empresa</th><th class="d-none d-sm-table-cell">Status</th><th class="text-end">Ações</th></tr></thead>
          <tbody>
            @for (d of itens(); track d.id) {
              <tr>
                <td class="fw-semibold">{{ d.nome }}</td>
                <td>{{ d.empresaNome }}</td>
                <td class="d-none d-sm-table-cell"><app-badge-ativo [ativo]="d.ativo" /></td>
                <td class="text-end text-nowrap">
                  <button class="btn btn-sm btn-primary btn-icone me-1" title="Editar" (click)="abrir(d)"><i class="bi bi-pencil"></i></button>
                  <button class="btn btn-sm btn-icone" [class]="d.ativo ? 'btn-danger' : 'btn-success'" [title]="d.ativo ? 'Inativar' : 'Ativar'" (click)="alternar(d)"><i class="bi" [class]="d.ativo ? 'bi-slash-circle' : 'bi-check-circle'"></i></button>
                </td>
              </tr>
            } @empty { <tr><td colspan="4" class="text-center text-body-secondary py-4">Nenhum departamento.</td></tr> }
          </tbody>
        </table>
      </div>
    </div></div>

    <app-modal [aberto]="aberto()" [titulo]="editId ? 'Editar departamento' : 'Novo departamento'" (fechar)="aberto.set(false)">
      <form #f="ngForm" (ngSubmit)="salvar()" class="d-contents">
        <div class="modal-body">
          <label class="form-label small" for="empresa">Empresa *</label>
          <select id="empresa" name="empresa" class="form-select mb-3" [(ngModel)]="form.empresaId" required>
            <option [ngValue]="null" disabled>Selecione</option>
            @for (e of empresasAtivas(); track e.id) { <option [ngValue]="e.id">{{ e.nome }}</option> }
          </select>
          <label class="form-label small" for="nome">Nome *</label>
          <input id="nome" name="nome" class="form-control" [(ngModel)]="form.nome" required maxlength="100" />
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-outline-secondary" (click)="aberto.set(false)">Cancelar</button>
          <button class="btn btn-primary" [disabled]="f.invalid">Salvar</button>
        </div>
      </form>
    </app-modal>
  `,
})
export class Departamentos {
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  private confirmacao = inject(ConfirmacaoService);
  protected itens = signal<Departamento[]>([]);
  protected empresas = signal<Empresa[]>([]);
  protected empresasAtivas = computed(() => this.empresas().filter((e) => e.ativo));
  protected busca = '';
  protected filtroEmpresa = '';
  protected filtroAtivo = 'true';
  protected aberto = signal(false);
  protected editId: string | null = null;
  protected form = { empresaId: null as string | null, nome: '' };
  private timer?: ReturnType<typeof setTimeout>;

  constructor() {
    this.api.empresas().subscribe((e) => this.empresas.set(e));
    this.carregar();
  }

  carregar() {
    this.api.departamentos({ busca: this.busca, empresaId: this.filtroEmpresa, ativo: this.filtroAtivo })
      .subscribe({ next: (d) => this.itens.set(d), error: (e) => this.notificacao.erro(e) });
  }

  buscarComAtraso() { clearTimeout(this.timer); this.timer = setTimeout(() => this.carregar(), 350); }

  abrir(d?: Departamento) {
    this.editId = d?.id ?? null;
    this.form = { empresaId: d?.empresaId ?? (this.filtroEmpresa || (this.empresasAtivas().length === 1 ? this.empresasAtivas()[0].id : null)), nome: d?.nome ?? '' };
    this.aberto.set(true);
  }

  salvar() {
    const dados = { empresaId: this.form.empresaId!, nome: this.form.nome };
    const req = this.editId ? this.api.atualizarDepartamento(this.editId, dados) : this.api.criarDepartamento(dados);
    req.subscribe({
      next: () => { this.notificacao.sucesso('Departamento salvo.'); this.aberto.set(false); this.carregar(); },
      error: (e) => this.notificacao.erro(e),
    });
  }

  async alternar(d: Departamento) {
    if (d.ativo && !(await this.confirmacao.perguntar(`Inativar o departamento ${d.nome}?`, { botao: 'Inativar', perigo: true }))) return;
    this.api.statusDepartamento(d.id, !d.ativo).subscribe({ next: () => this.carregar(), error: (x) => this.notificacao.erro(x) });
  }
}
