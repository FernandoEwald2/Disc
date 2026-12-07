import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { Avaliacao, Colaborador, ColaboradorRequest, Departamento, Empresa, Paged } from '../../core/models';
import { NotificacaoService } from '../../core/notificacao.service';
import { BadgeAtivo, BadgePerfil } from '../../shared/badges';
import { CompartilharLink } from '../../shared/compartilhar-link';
import { ConfirmacaoService } from '../../shared/confirmacao';
import { Modal } from '../../shared/modal';
import { Paginacao } from '../../shared/paginacao';

@Component({
  selector: 'app-colaboradores',
  imports: [FormsModule, RouterLink, DatePipe, Modal, Paginacao, BadgeAtivo, BadgePerfil, CompartilharLink],
  template: `
    <div class="d-flex justify-content-between align-items-center mb-3 gap-2 flex-wrap">
      <h1 class="pagina-titulo">Colaboradores</h1>
      <button class="btn btn-primary btn-sm" (click)="novo()"><i class="bi bi-plus-lg"></i> Novo colaborador</button>
    </div>

    <div class="card mb-3">
      <div class="card-body row g-2">
        <div class="col-12 col-md-4">
          <input class="form-control form-control-sm" placeholder="Buscar por nome, e-mail ou cargo" [(ngModel)]="busca" (ngModelChange)="buscarComAtraso()" />
        </div>
        <div class="col-6 col-md-3">
          <select class="form-select form-select-sm" [(ngModel)]="filtroEmpresa" (ngModelChange)="filtroDepartamento = ''; carregar(1)">
            <option value="">Todas as empresas</option>
            @for (e of empresas(); track e.id) { <option [value]="e.id">{{ e.nome }}</option> }
          </select>
        </div>
        <div class="col-6 col-md-2">
          <select class="form-select form-select-sm" [(ngModel)]="filtroDepartamento" (ngModelChange)="carregar(1)">
            <option value="">Departamentos</option>
            @for (d of departamentosDoFiltro(); track d.id) { <option [value]="d.id">{{ d.nome }}</option> }
          </select>
        </div>
        <div class="col-6 col-md-2">
          <select class="form-select form-select-sm" [(ngModel)]="filtroTipo" (ngModelChange)="carregar(1)">
            <option value="">Todos os tipos</option>
            <option value="Colaborador">Colaboradores</option>
            <option value="Candidato">Candidatos</option>
          </select>
        </div>
        <div class="col-6 col-md-1">
          <select class="form-select form-select-sm" [(ngModel)]="filtroAtivo" (ngModelChange)="carregar(1)">
            <option value="true">Ativos</option>
            <option value="false">Inativos</option>
            <option value="">Todos</option>
          </select>
        </div>
      </div>
    </div>

    <div class="card">
      <div class="card-body">
        @if (pagina()?.items?.length === 0) {
          <p class="text-body-secondary text-center my-4">Nenhum colaborador encontrado.</p>
        } @else {
          <div class="table-responsive">
            <table class="table table-hover mb-0">
              <thead>
                <tr>
                  <th>Nome</th>
                  <th class="d-none d-md-table-cell">Empresa / Departamento</th>
                  <th class="d-none d-lg-table-cell">Cargo</th>
                  <th class="text-center">Perfil</th>
                  <th class="d-none d-sm-table-cell">Status</th>
                  <th class="text-end">Ações</th>
                </tr>
              </thead>
              <tbody>
                @for (c of pagina()?.items; track c.id) {
                  <tr [class.text-body-secondary]="!c.ativo">
                    <td>
                      <div class="fw-semibold">{{ c.nome }}</div>
                      @if (!c.anonimizadoEm) { <small class="text-body-secondary">{{ c.email }}</small> }
                      @if (c.tipo === 'Candidato') { <span class="badge text-bg-info ms-1">Candidato</span> }
                      @if (c.anonimizadoEm) { <span class="badge text-bg-secondary ms-1" [title]="'Dados apagados em ' + (c.anonimizadoEm | date: 'dd/MM/yyyy')">Anonimizado</span> }
                    </td>
                    <td class="d-none d-md-table-cell">{{ c.empresaNome }}<br /><small class="text-body-secondary">{{ c.departamentoNome || '—' }}</small></td>
                    <td class="d-none d-lg-table-cell">{{ c.cargo || '—' }}</td>
                    <td class="text-center">
                      <app-badge-perfil [perfil]="c.ultimoPerfil" />
                      @if (c.ultimaAvaliacaoEm) { <br /><small class="text-body-secondary">{{ c.ultimaAvaliacaoEm | date: 'dd/MM/yy' }}</small> }
                    </td>
                    <td class="d-none d-sm-table-cell"><app-badge-ativo [ativo]="c.ativo" /></td>
                    <td class="text-end"><div class="acoes">
                      @if (c.ativo) {
                        <button class="btn btn-sm btn-outline-primary btn-icone me-1" title="Enviar avaliação DISC" (click)="gerarAvaliacao(c)"><i class="bi bi-send"></i></button>
                      }
                      <a class="btn btn-sm btn-outline-secondary btn-icone me-1" title="Histórico de avaliações" routerLink="../avaliacoes" [queryParams]="{ colaboradorId: c.id }"><i class="bi bi-clock-history"></i></a>
                      @if (!c.anonimizadoEm) {
                        <button class="btn btn-sm btn-primary btn-icone me-1" title="Editar" (click)="editar(c)"><i class="bi bi-pencil"></i></button>
                        <button class="btn btn-sm btn-icone" [class]="c.ativo ? 'btn-danger' : 'btn-success'" [class.me-1]="!c.ativo" [title]="c.ativo ? 'Inativar' : 'Ativar'" (click)="alternarStatus(c)">
                          <i class="bi" [class]="c.ativo ? 'bi-slash-circle' : 'bi-check-circle'"></i>
                        </button>
                        @if (!c.ativo) {
                          <button class="btn btn-sm btn-outline-danger btn-icone" title="Anonimizar dados (LGPD)" (click)="anonimizar(c)"><i class="bi bi-eraser"></i></button>
                        }
                      }
                    </div></td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        }
        <app-paginacao [pagina]="pagina()?.page ?? 1" [totalPaginas]="pagina()?.totalPages ?? 0" [total]="pagina()?.totalItems ?? 0" (mudar)="carregar($event)" />
      </div>
    </div>

    <!-- Formulário -->
    <app-modal [aberto]="formAberto()" [titulo]="editandoId() ? 'Editar colaborador' : 'Novo colaborador'" tamanho="modal-lg" (fechar)="formAberto.set(false)">
      <form #f="ngForm" (ngSubmit)="salvar()" class="d-contents">
        <div class="modal-body row g-3">
          <div class="col-md-8">
            <label class="form-label small" for="nome">Nome completo *</label>
            <input id="nome" name="nome" class="form-control" [(ngModel)]="form.nome" required maxlength="150" />
          </div>
          <div class="col-md-4">
            <label class="form-label small" for="tipo">Tipo *</label>
            <select id="tipo" name="tipo" class="form-select" [(ngModel)]="form.tipo" required>
              <option value="Colaborador">Colaborador</option>
              <option value="Candidato">Candidato</option>
            </select>
          </div>
          <div class="col-md-6">
            <label class="form-label small" for="email">E-mail *</label>
            <input id="email" name="email" type="email" class="form-control" [(ngModel)]="form.email" required email maxlength="150" />
          </div>
          <div class="col-md-6">
            <label class="form-label small" for="telefone">Telefone / WhatsApp</label>
            <input id="telefone" name="telefone" type="tel" class="form-control" [(ngModel)]="form.telefone" maxlength="20" />
          </div>
          <div class="col-md-6">
            <label class="form-label small" for="empresa">Empresa *</label>
            <select id="empresa" name="empresa" class="form-select" [(ngModel)]="form.empresaId" (ngModelChange)="form.departamentoId = null" required>
              <option [ngValue]="null" disabled>Selecione</option>
              @for (e of empresasAtivas(); track e.id) { <option [ngValue]="e.id">{{ e.nome }}</option> }
            </select>
          </div>
          <div class="col-md-6">
            <label class="form-label small" for="departamento">Departamento</label>
            <select id="departamento" name="departamento" class="form-select" [(ngModel)]="form.departamentoId">
              <option [ngValue]="null">Sem departamento</option>
              @for (d of departamentosDaEmpresa(form.empresaId); track d.id) { <option [ngValue]="d.id">{{ d.nome }}</option> }
            </select>
          </div>
          <div class="col-md-6">
            <label class="form-label small" for="cargo">Cargo</label>
            <input id="cargo" name="cargo" class="form-control" [(ngModel)]="form.cargo" maxlength="100" />
          </div>
          <div class="col-md-6">
            <label class="form-label small" for="cpf">CPF</label>
            <input id="cpf" name="cpf" class="form-control" inputmode="numeric" [(ngModel)]="form.cpf" [placeholder]="cpfAtual() || '000.000.000-00'" maxlength="14" />
            @if (editandoId()) { <div class="form-text">Deixe em branco para manter o CPF atual.</div> }
          </div>
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-outline-secondary" (click)="formAberto.set(false)">Cancelar</button>
          <button class="btn btn-primary" [disabled]="f.invalid || salvando()">Salvar</button>
        </div>
      </form>
    </app-modal>

    <!-- Link gerado -->
    <app-modal [aberto]="!!avaliacaoGerada()" titulo="Avaliação gerada" (fechar)="avaliacaoGerada.set(null)">
      @if (avaliacaoGerada(); as a) {
        <div class="modal-body">
          <p>Envie o link para <strong>{{ a.colaboradorNome }}</strong>. Ele vale até {{ a.expiraEm | date: 'dd/MM/yyyy' }}.</p>
          <app-compartilhar-link [token]="a.token" [nome]="a.colaboradorNome" [emailDestino]="a.colaboradorEmail" />
        </div>
        <div class="modal-footer"><button class="btn btn-primary" (click)="avaliacaoGerada.set(null)">Concluir</button></div>
      }
    </app-modal>
  `,
})
export class Colaboradores {
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  private confirmacao = inject(ConfirmacaoService);

  protected pagina = signal<Paged<Colaborador> | null>(null);
  protected empresas = signal<Empresa[]>([]);
  protected departamentos = signal<Departamento[]>([]);
  protected empresasAtivas = computed(() => this.empresas().filter((e) => e.ativo));
  protected departamentosDoFiltro = computed(() => this.departamentos().filter((d) => !this.filtroEmpresa || d.empresaId === this.filtroEmpresa));

  protected busca = '';
  protected filtroEmpresa = '';
  protected filtroDepartamento = '';
  protected filtroTipo = '';
  protected filtroAtivo = 'true';
  private paginaAtual = 1;
  private timer?: ReturnType<typeof setTimeout>;

  protected formAberto = signal(false);
  protected editandoId = signal<string | null>(null);
  protected cpfAtual = signal<string | null>(null);
  protected salvando = signal(false);
  protected form: ColaboradorRequest = this.vazio();
  protected avaliacaoGerada = signal<Avaliacao | null>(null);

  constructor() {
    this.api.empresas().subscribe((e) => this.empresas.set(e));
    this.api.departamentos({ ativo: true }).subscribe((d) => this.departamentos.set(d));
    this.carregar(1);
  }

  carregar(pagina = this.paginaAtual) {
    this.paginaAtual = pagina;
    this.api
      .colaboradores({
        page: pagina, pageSize: 15, busca: this.busca, empresaId: this.filtroEmpresa,
        departamentoId: this.filtroDepartamento, tipo: this.filtroTipo, ativo: this.filtroAtivo,
      })
      .subscribe({ next: (p) => this.pagina.set(p), error: (e) => this.notificacao.erro(e) });
  }

  buscarComAtraso() {
    clearTimeout(this.timer);
    this.timer = setTimeout(() => this.carregar(1), 350);
  }

  protected departamentosDaEmpresa(empresaId: string | null) {
    return this.departamentos().filter((d) => d.empresaId === empresaId);
  }

  novo() {
    this.form = this.vazio();
    if (this.empresasAtivas().length === 1) this.form.empresaId = this.empresasAtivas()[0].id;
    this.editandoId.set(null);
    this.cpfAtual.set(null);
    this.formAberto.set(true);
  }

  editar(c: Colaborador) {
    this.form = {
      empresaId: c.empresaId, departamentoId: c.departamentoId ?? null, nome: c.nome, email: c.email,
      cpf: null, telefone: c.telefone ?? null, cargo: c.cargo ?? null, tipo: c.tipo,
    };
    this.editandoId.set(c.id);
    this.cpfAtual.set(c.cpfMascarado ?? null);
    this.formAberto.set(true);
  }

  salvar() {
    const id = this.editandoId();
    // Na edição, CPF vazio significa "manter o atual"
    const dados = { ...this.form, cpf: this.form.cpf?.trim() || (id ? null : '') };
    this.salvando.set(true);
    (id ? this.api.atualizarColaborador(id, dados) : this.api.criarColaborador(dados)).subscribe({
      next: () => {
        this.notificacao.sucesso('Colaborador salvo.');
        this.formAberto.set(false);
        this.salvando.set(false);
        this.carregar();
      },
      error: (e) => {
        this.notificacao.erro(e);
        this.salvando.set(false);
      },
    });
  }

  async alternarStatus(c: Colaborador) {
    if (c.ativo && !(await this.confirmacao.perguntar(`Inativar ${c.nome}?`, { botao: 'Inativar', perigo: true }))) return;
    this.api.statusColaborador(c.id, !c.ativo).subscribe({
      next: () => {
        this.notificacao.sucesso(c.ativo ? 'Colaborador inativado.' : 'Colaborador ativado.');
        this.carregar();
      },
      error: (e) => this.notificacao.erro(e),
    });
  }

  /** LGPD: apaga os dados pessoais de quem saiu da base. O perfil fica só nas estatísticas. */
  async anonimizar(c: Colaborador) {
    const ok = await this.confirmacao.perguntar(
      `Anonimizar ${c.nome}? Nome, e-mail, CPF, telefone e as respostas do questionário serão apagados de vez. ` +
        'O perfil DISC continua apenas nas estatísticas. Esta ação não pode ser desfeita.',
      { botao: 'Anonimizar', perigo: true },
    );
    if (!ok) return;
    this.api.anonimizarColaborador(c.id).subscribe({
      next: () => {
        this.notificacao.sucesso('Dados anonimizados.');
        this.carregar();
      },
      error: (e) => this.notificacao.erro(e),
    });
  }

  async gerarAvaliacao(c: Colaborador) {
    if (!(await this.confirmacao.perguntar(`Gerar um link de avaliação DISC para ${c.nome}?`, { botao: 'Gerar link' }))) return;
    this.api.criarAvaliacao(c.id).subscribe({
      next: (a) => this.avaliacaoGerada.set(a),
      error: (e) => this.notificacao.erro(e),
    });
  }

  private vazio(): ColaboradorRequest {
    return { empresaId: null, departamentoId: null, nome: '', email: '', cpf: null, telefone: null, cargo: null, tipo: 'Colaborador' };
  }
}
