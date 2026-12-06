import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { Paged, Perfil, Usuario, UsuarioRequest } from '../../core/models';
import { NotificacaoService } from '../../core/notificacao.service';
import { BadgeAtivo } from '../../shared/badges';
import { ConfirmacaoService } from '../../shared/confirmacao';
import { Modal } from '../../shared/modal';
import { Paginacao } from '../../shared/paginacao';

@Component({
  selector: 'app-usuarios',
  imports: [FormsModule, DatePipe, Modal, Paginacao, BadgeAtivo],
  template: `
    <div class="d-flex justify-content-between align-items-center mb-3 gap-2 flex-wrap">
      <h1 class="pagina-titulo">Usuários do sistema</h1>
      <button class="btn btn-primary btn-sm" (click)="abrir()"><i class="bi bi-plus-lg"></i> Novo usuário</button>
    </div>
    <div class="card mb-3"><div class="card-body row g-2">
      <div class="col-8 col-md-6"><input class="form-control form-control-sm" placeholder="Buscar por nome, login ou e-mail" [(ngModel)]="busca" (ngModelChange)="buscarComAtraso()" /></div>
      <div class="col-4 col-md-2">
        <select class="form-select form-select-sm" [(ngModel)]="filtroAtivo" (ngModelChange)="carregar(1)">
          <option value="true">Ativos</option><option value="false">Inativos</option><option value="">Todos</option>
        </select>
      </div>
    </div></div>
    <div class="card"><div class="card-body">
      <div class="table-responsive">
        <table class="table table-hover mb-0">
          <thead><tr><th>Nome</th><th class="d-none d-md-table-cell">Login</th><th>Perfis</th><th class="d-none d-lg-table-cell">Criado em</th><th class="d-none d-sm-table-cell">Status</th><th class="text-end">Ações</th></tr></thead>
          <tbody>
            @for (u of pagina()?.items; track u.id) {
              <tr>
                <td><div class="fw-semibold">{{ u.nome }}</div><small class="text-body-secondary">{{ u.email }}</small></td>
                <td class="d-none d-md-table-cell">{{ u.login }}</td>
                <td>@for (p of u.perfis; track p) { <span class="badge text-bg-light border me-1">{{ p }}</span> }</td>
                <td class="d-none d-lg-table-cell">{{ u.criadoEm | date: 'dd/MM/yyyy' }}</td>
                <td class="d-none d-sm-table-cell"><app-badge-ativo [ativo]="u.ativo" /></td>
                <td class="text-end text-nowrap">
                  <button class="btn btn-sm btn-primary btn-icone me-1" title="Editar" (click)="abrir(u)"><i class="bi bi-pencil"></i></button>
                  <button class="btn btn-sm btn-icone" [class]="u.ativo ? 'btn-danger' : 'btn-success'" [title]="u.ativo ? 'Inativar' : 'Ativar'" (click)="alternar(u)"><i class="bi" [class]="u.ativo ? 'bi-slash-circle' : 'bi-check-circle'"></i></button>
                </td>
              </tr>
            } @empty { <tr><td colspan="6" class="text-center text-body-secondary py-4">Nenhum usuário.</td></tr> }
          </tbody>
        </table>
      </div>
      <app-paginacao [pagina]="pagina()?.page ?? 1" [totalPaginas]="pagina()?.totalPages ?? 0" [total]="pagina()?.totalItems ?? 0" (mudar)="carregar($event)" />
    </div></div>

    <app-modal [aberto]="aberto()" [titulo]="editId ? 'Editar usuário' : 'Novo usuário'" (fechar)="aberto.set(false)">
      <form #f="ngForm" (ngSubmit)="salvar()" class="d-contents">
        <div class="modal-body row g-3">
          <div class="col-12"><label class="form-label small" for="nome">Nome *</label><input id="nome" name="nome" class="form-control" [(ngModel)]="form.nome" required maxlength="150" /></div>
          <div class="col-md-6"><label class="form-label small" for="login">Login *</label><input id="login" name="login" class="form-control" autocapitalize="none" [(ngModel)]="form.login" required maxlength="100" pattern="[a-zA-Z0-9._-]+" /></div>
          <div class="col-md-6"><label class="form-label small" for="email">E-mail *</label><input id="email" name="email" type="email" class="form-control" [(ngModel)]="form.email" required email /></div>
          <div class="col-12">
            <label class="form-label small" for="senha">{{ editId ? 'Nova senha (opcional)' : 'Senha *' }}</label>
            <input id="senha" name="senha" type="password" class="form-control" autocomplete="new-password" [(ngModel)]="form.senha" [required]="!editId" minlength="8" />
            <div class="form-text">Mínimo de 8 caracteres, com letras e números.</div>
          </div>
          <div class="col-12">
            <span class="form-label small d-block">Perfis *</span>
            @for (p of perfisAtivos(); track p.id) {
              <div class="form-check form-check-inline">
                <input class="form-check-input" type="checkbox" [id]="'p' + p.id" [checked]="form.perfilIds.includes(p.id)" (change)="alternarPerfil(p.id)" />
                <label class="form-check-label" [for]="'p' + p.id">{{ p.nome }}</label>
              </div>
            }
          </div>
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-outline-secondary" (click)="aberto.set(false)">Cancelar</button>
          <button class="btn btn-primary" [disabled]="f.invalid || form.perfilIds.length === 0">Salvar</button>
        </div>
      </form>
    </app-modal>
  `,
})
export class Usuarios {
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  private confirmacao = inject(ConfirmacaoService);
  protected pagina = signal<Paged<Usuario> | null>(null);
  protected perfis = signal<Perfil[]>([]);
  protected perfisAtivos = computed(() => this.perfis().filter((p) => p.ativo));
  protected busca = '';
  protected filtroAtivo = 'true';
  protected aberto = signal(false);
  protected editId: string | null = null;
  protected form: UsuarioRequest = { nome: '', login: '', email: '', senha: '', perfilIds: [] };
  private paginaAtual = 1;
  private timer?: ReturnType<typeof setTimeout>;

  constructor() {
    this.api.perfis().subscribe((p) => this.perfis.set(p));
    this.carregar(1);
  }

  carregar(pagina = this.paginaAtual) {
    this.paginaAtual = pagina;
    this.api.usuarios({ page: pagina, pageSize: 15, busca: this.busca, ativo: this.filtroAtivo })
      .subscribe({ next: (p) => this.pagina.set(p), error: (e) => this.notificacao.erro(e) });
  }

  buscarComAtraso() { clearTimeout(this.timer); this.timer = setTimeout(() => this.carregar(1), 350); }

  abrir(u?: Usuario) {
    this.editId = u?.id ?? null;
    const rh = this.perfis().find((p) => p.nome === 'rh');
    this.form = { nome: u?.nome ?? '', login: u?.login ?? '', email: u?.email ?? '', senha: '', perfilIds: u ? [...u.perfilIds] : rh ? [rh.id] : [] };
    this.aberto.set(true);
  }

  alternarPerfil(id: string) {
    this.form.perfilIds = this.form.perfilIds.includes(id) ? this.form.perfilIds.filter((x) => x !== id) : [...this.form.perfilIds, id];
  }

  salvar() {
    const dados = { ...this.form, senha: this.form.senha || null };
    const req = this.editId ? this.api.atualizarUsuario(this.editId, dados) : this.api.criarUsuario(dados);
    req.subscribe({
      next: () => { this.notificacao.sucesso('Usuário salvo.'); this.aberto.set(false); this.carregar(); },
      error: (e) => this.notificacao.erro(e),
    });
  }

  async alternar(u: Usuario) {
    if (u.ativo && !(await this.confirmacao.perguntar(`Inativar ${u.nome}? Ele não conseguirá mais entrar.`, { botao: 'Inativar', perigo: true }))) return;
    this.api.statusUsuario(u.id, !u.ativo).subscribe({ next: () => this.carregar(), error: (x) => this.notificacao.erro(x) });
  }
}
