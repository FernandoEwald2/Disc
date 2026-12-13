import { DatePipe } from '@angular/common';
import { Component, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { ApiService } from '../../core/api.service';
import { Avaliacao, Colaborador, Empresa, Paged } from '../../core/models';
import { NotificacaoService } from '../../core/notificacao.service';
import { RecursosService } from '../../core/recursos.service';
import { BadgePerfil, BadgeStatus } from '../../shared/badges';
import { CompartilharLink } from '../../shared/compartilhar-link';
import { ConfirmacaoService } from '../../shared/confirmacao';
import { Modal } from '../../shared/modal';
import { Paginacao } from '../../shared/paginacao';

@Component({
  selector: 'app-avaliacoes',
  imports: [FormsModule, RouterLink, DatePipe, Modal, Paginacao, BadgePerfil, BadgeStatus, CompartilharLink],
  template: `
    <div class="d-flex justify-content-between align-items-center mb-3 gap-2 flex-wrap">
      <h1 class="pagina-titulo">Avaliações DISC</h1>
      <button class="btn btn-primary btn-sm" (click)="abrirNova()"><i class="bi bi-send"></i> Nova avaliação</button>
    </div>

    @if (colaboradorId()) {
      <div class="alert alert-info py-2 d-flex justify-content-between align-items-center">
        <span>Exibindo o histórico de um colaborador.</span>
        <a class="btn btn-sm btn-outline-primary" routerLink="." [queryParams]="{}">Ver todas</a>
      </div>
    }

    <div class="card mb-3">
      <div class="card-body row g-2">
        <div class="col-12 col-md-4">
          <input class="form-control form-control-sm" placeholder="Buscar colaborador" [(ngModel)]="busca" (ngModelChange)="buscarComAtraso()" />
        </div>
        <div class="col-6 col-md-3">
          <select class="form-select form-select-sm" [(ngModel)]="filtroStatus" (ngModelChange)="carregar(1)">
            <option value="">Todos os status</option>
            <option value="Pendente">Pendentes</option>
            <option value="Concluida">Concluídas</option>
            <option value="Expirada">Expiradas</option>
            <option value="Cancelada">Canceladas</option>
          </select>
        </div>
        <div class="col-6 col-md-3">
          <select class="form-select form-select-sm" [(ngModel)]="filtroEmpresa" (ngModelChange)="carregar(1)">
            <option value="">Todas as empresas</option>
            @for (e of empresas(); track e.id) { <option [value]="e.id">{{ e.nome }}</option> }
          </select>
        </div>
        <div class="col-12 col-md-2">
          <select class="form-select form-select-sm" [(ngModel)]="filtroPerfil" (ngModelChange)="carregar(1)">
            <option value="">Todos os perfis</option>
            <option value="D">D - Dominância</option>
            <option value="I">I - Influência</option>
            <option value="S">S - Estabilidade</option>
            <option value="C">C - Conformidade</option>
            <option value="EQ">EQ - Equilibrado</option>
          </select>
        </div>
      </div>
    </div>

    <div class="card">
      <div class="card-body">
        @if (pagina()?.items?.length === 0) {
          <p class="text-body-secondary text-center my-4">Nenhuma avaliação encontrada.</p>
        } @else {
          <div class="table-responsive">
            <table class="table table-hover mb-0">
              <thead>
                <tr>
                  <th>Colaborador</th>
                  <th class="d-none d-md-table-cell">Enviada em</th>
                  <th class="d-none d-lg-table-cell">Prazo / Conclusão</th>
                  <th>Status</th>
                  <th class="text-center">Perfil</th>
                  <th class="text-end">Ações</th>
                </tr>
              </thead>
              <tbody>
                @for (a of pagina()?.items; track a.id) {
                  <tr>
                    <td>
                      <div class="fw-semibold">{{ a.colaboradorNome }}</div>
                      <small class="text-body-secondary">{{ a.cargo || a.colaboradorEmail }} · {{ a.departamentoNome || a.empresaNome }}</small>
                    </td>
                    <td class="d-none d-md-table-cell">{{ a.criadoEm | date: 'dd/MM/yy HH:mm' }}</td>
                    <td class="d-none d-lg-table-cell">
                      @if (a.concluidaEm) { {{ a.concluidaEm | date: 'dd/MM/yy HH:mm' }} } @else { até {{ a.expiraEm | date: 'dd/MM/yy' }} }
                    </td>
                    <td><app-badge-status [status]="a.status" /></td>
                    <td class="text-center"><app-badge-perfil [perfil]="a.perfil" /></td>
                    <td class="text-end text-nowrap">
                      @if (a.status === 'Concluida') {
                        <a class="btn btn-sm btn-primary" [routerLink]="[a.id]"><i class="bi bi-bar-chart"></i> <span class="d-none d-sm-inline">Resultado</span></a>
                      }
                      @if (a.status === 'Pendente') {
                        <button class="btn btn-sm btn-outline-primary btn-icone me-1" title="Compartilhar link" (click)="linkAberto.set(a)"><i class="bi bi-share"></i></button>
                        <button class="btn btn-sm btn-outline-danger btn-icone" title="Cancelar" (click)="cancelar(a)"><i class="bi bi-x-lg"></i></button>
                      }
                      @if (a.status === 'Expirada' || a.status === 'Cancelada') {
                        <button class="btn btn-sm btn-outline-secondary" title="Gerar novo link" (click)="reenviar(a)"><i class="bi bi-arrow-repeat"></i> <span class="d-none d-sm-inline">Reenviar</span></button>
                      }
                    </td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        }
        <app-paginacao [pagina]="pagina()?.page ?? 1" [totalPaginas]="pagina()?.totalPages ?? 0" [total]="pagina()?.totalItems ?? 0" (mudar)="carregar($event)" />
      </div>
    </div>

    <!-- Nova avaliação -->
    <app-modal [aberto]="novaAberta()" titulo="Nova avaliação DISC" (fechar)="novaAberta.set(false)">
      <div class="modal-body">
        <label class="form-label small" for="buscaColab">Colaborador</label>
        <input id="buscaColab" class="form-control mb-2" placeholder="Digite para buscar" [(ngModel)]="buscaColaborador" (ngModelChange)="buscarColaboradores()" />
        <div class="list-group mb-3" style="max-height: 260px; overflow: auto">
          @for (c of colaboradores(); track c.id) {
            <button type="button" class="list-group-item list-group-item-action" [class.active]="selecionado()?.id === c.id" (click)="selecionado.set(c)">
              <div class="fw-semibold">{{ c.nome }}</div>
              <small [class.text-body-secondary]="selecionado()?.id !== c.id">{{ c.cargo || c.email }} · {{ c.empresaNome }}</small>
            </button>
          } @empty {
            <div class="text-body-secondary small p-2">Nenhum colaborador ativo encontrado. <a routerLink="../colaboradores" (click)="novaAberta.set(false)">Cadastrar</a></div>
          }
        </div>
        <label class="form-label small" for="dias">Validade do link (dias)</label>
        <input id="dias" type="number" min="1" max="90" class="form-control" style="max-width: 120px" [(ngModel)]="diasValidade" />
        @if (recursos.email()) {
          <div class="form-check mt-3">
            <input id="enviarEmail" type="checkbox" class="form-check-input" [(ngModel)]="enviarEmail" />
            <label class="form-check-label" for="enviarEmail">Enviar o convite por e-mail agora</label>
            @if (selecionado(); as c) { <div class="small text-body-secondary">{{ c.email }}</div> }
          </div>
        }
      </div>
      <div class="modal-footer">
        <button class="btn btn-outline-secondary" (click)="novaAberta.set(false)">Cancelar</button>
        <button class="btn btn-primary" [disabled]="!selecionado() || criando()" (click)="criar()">Gerar link</button>
      </div>
    </app-modal>

    <!-- Link -->
    <app-modal [aberto]="!!linkAberto()" titulo="Link da avaliação" (fechar)="linkAberto.set(null)">
      @if (linkAberto(); as a) {
        <div class="modal-body">
          <p>Envie para <strong>{{ a.colaboradorNome }}</strong>. Válido até {{ a.expiraEm | date: 'dd/MM/yyyy' }}.</p>
          <app-compartilhar-link [avaliacao]="a" />
        </div>
        <div class="modal-footer"><button class="btn btn-primary" (click)="linkAberto.set(null)">Fechar</button></div>
      }
    </app-modal>
  `,
})
export class Avaliacoes {
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  private confirmacao = inject(ConfirmacaoService);
  protected recursos = inject(RecursosService);

  // Parâmetros de URL (?status=...&colaboradorId=...&nova=1)
  readonly status = input<string>();
  readonly colaboradorId = input<string>();
  readonly nova = input<string>();

  protected pagina = signal<Paged<Avaliacao> | null>(null);
  protected empresas = signal<Empresa[]>([]);
  protected busca = '';
  protected filtroStatus = '';
  protected filtroEmpresa = '';
  protected filtroPerfil = '';
  private paginaAtual = 1;
  private timer?: ReturnType<typeof setTimeout>;

  protected novaAberta = signal(false);
  protected colaboradores = signal<Colaborador[]>([]);
  protected selecionado = signal<Colaborador | null>(null);
  protected buscaColaborador = '';
  protected diasValidade = 7;
  protected enviarEmail = true;
  protected criando = signal(false);
  protected linkAberto = signal<Avaliacao | null>(null);

  ngOnInit() {
    this.filtroStatus = this.status() ?? '';
    this.api.empresas({ ativo: true }).subscribe((e) => this.empresas.set(e));
    this.carregar(1);
    if (this.nova()) this.abrirNova();
  }

  carregar(pagina = this.paginaAtual) {
    this.paginaAtual = pagina;
    this.api
      .avaliacoes({
        page: pagina, pageSize: 15, busca: this.busca, status: this.filtroStatus,
        empresaId: this.filtroEmpresa, perfil: this.filtroPerfil, colaboradorId: this.colaboradorId(),
      })
      .subscribe({ next: (p) => this.pagina.set(p), error: (e) => this.notificacao.erro(e) });
  }

  buscarComAtraso() {
    clearTimeout(this.timer);
    this.timer = setTimeout(() => this.carregar(1), 350);
  }

  abrirNova() {
    this.selecionado.set(null);
    this.buscaColaborador = '';
    this.diasValidade = 7;
    this.buscarColaboradores();
    this.novaAberta.set(true);
  }

  buscarColaboradores() {
    clearTimeout(this.timer);
    this.timer = setTimeout(() =>
      this.api.colaboradores({ busca: this.buscaColaborador, ativo: true, pageSize: 30 }).subscribe((p) => this.colaboradores.set(p.items)), 250);
  }

  criar() {
    const c = this.selecionado();
    if (!c) return;
    const comEmail = this.enviarEmail && this.recursos.email();
    this.criando.set(true);
    this.api.criarAvaliacao(c.id, this.diasValidade, comEmail).pipe(finalize(() => this.criando.set(false))).subscribe({
      next: (a) => {
        if (comEmail && a.conviteEnviadoEm) this.notificacao.sucesso('Convite enviado por e-mail.');
        if (comEmail && !a.conviteEnviadoEm) this.notificacao.info('O e-mail não saiu. Envie o link por outro meio.');
        this.novaAberta.set(false);
        this.linkAberto.set(a);
        this.carregar(1);
      },
      error: (e) => this.notificacao.erro(e),
    });
  }

  reenviar(a: Avaliacao) {
    this.api.criarAvaliacao(a.colaboradorId).subscribe({
      next: (nova) => {
        this.linkAberto.set(nova);
        this.carregar(1);
      },
      error: (e) => this.notificacao.erro(e),
    });
  }

  async cancelar(a: Avaliacao) {
    if (!(await this.confirmacao.perguntar(`Cancelar a avaliação de ${a.colaboradorNome}? O link deixará de funcionar.`, { botao: 'Cancelar avaliação', perigo: true }))) return;
    this.api.cancelarAvaliacao(a.id).subscribe({
      next: () => {
        this.notificacao.sucesso('Avaliação cancelada.');
        this.carregar();
      },
      error: (e) => this.notificacao.erro(e),
    });
  }
}
