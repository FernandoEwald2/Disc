import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { Perfil } from '../../core/models';
import { NotificacaoService } from '../../core/notificacao.service';
import { BadgeAtivo } from '../../shared/badges';
import { Modal } from '../../shared/modal';

@Component({
  selector: 'app-perfis',
  imports: [FormsModule, Modal, BadgeAtivo],
  template: `
    <div class="d-flex justify-content-between align-items-center mb-3 gap-2 flex-wrap">
      <h1 class="pagina-titulo">Perfis de acesso</h1>
      <button class="btn btn-primary btn-sm" (click)="abrir()"><i class="bi bi-plus-lg"></i> Novo perfil</button>
    </div>
    <div class="alert alert-light border small">
      <strong>admin</strong>: acesso total. <strong>rh</strong>: colaboradores, empresas, departamentos e avaliações.
      Perfis criados aqui servem para organização e ainda não liberam telas.
    </div>
    <div class="card"><div class="card-body">
      <div class="table-responsive">
        <table class="table table-hover mb-0">
          <thead><tr><th>Nome</th><th class="d-none d-md-table-cell">Descrição</th><th>Status</th><th class="text-end">Ações</th></tr></thead>
          <tbody>
            @for (p of itens(); track p.id) {
              <tr>
                <td class="fw-semibold">{{ p.nome }} @if (p.sistema) { <span class="badge text-bg-light border">sistema</span> }</td>
                <td class="d-none d-md-table-cell">{{ p.descricao || '—' }}</td>
                <td><app-badge-ativo [ativo]="p.ativo" /></td>
                <td class="text-end text-nowrap">
                  <button class="btn btn-sm btn-primary btn-icone me-1" title="Editar" (click)="abrir(p)"><i class="bi bi-pencil"></i></button>
                  <button class="btn btn-sm btn-icone" [class]="p.ativo ? 'btn-danger' : 'btn-success'" [disabled]="p.sistema" [title]="p.ativo ? 'Inativar' : 'Ativar'" (click)="alternar(p)"><i class="bi" [class]="p.ativo ? 'bi-slash-circle' : 'bi-check-circle'"></i></button>
                </td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    </div></div>

    <app-modal [aberto]="aberto()" [titulo]="editando()?.id ? 'Editar perfil' : 'Novo perfil'" (fechar)="aberto.set(false)">
      <form #f="ngForm" (ngSubmit)="salvar()" class="d-contents">
        <div class="modal-body">
          <label class="form-label small" for="nome">Nome *</label>
          <input id="nome" name="nome" class="form-control mb-3" [(ngModel)]="form.nome" required maxlength="50" [readonly]="editando()?.sistema" />
          <label class="form-label small" for="descricao">Descrição</label>
          <textarea id="descricao" name="descricao" class="form-control" rows="3" [(ngModel)]="form.descricao" maxlength="500"></textarea>
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-outline-secondary" (click)="aberto.set(false)">Cancelar</button>
          <button class="btn btn-primary" [disabled]="f.invalid">Salvar</button>
        </div>
      </form>
    </app-modal>
  `,
})
export class Perfis {
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  protected itens = signal<Perfil[]>([]);
  protected aberto = signal(false);
  protected editando = signal<Perfil | null>(null);
  protected form = { nome: '', descricao: '' as string | null };

  constructor() { this.carregar(); }

  carregar() {
    this.api.perfis().subscribe({ next: (p) => this.itens.set(p), error: (e) => this.notificacao.erro(e) });
  }

  abrir(p?: Perfil) {
    this.editando.set(p ?? null);
    this.form = { nome: p?.nome ?? '', descricao: p?.descricao ?? '' };
    this.aberto.set(true);
  }

  salvar() {
    const id = this.editando()?.id;
    (id ? this.api.atualizarPerfil(id, this.form) : this.api.criarPerfil(this.form)).subscribe({
      next: () => { this.notificacao.sucesso('Perfil salvo.'); this.aberto.set(false); this.carregar(); },
      error: (e) => this.notificacao.erro(e),
    });
  }

  alternar(p: Perfil) {
    this.api.statusPerfil(p.id, !p.ativo).subscribe({ next: () => this.carregar(), error: (x) => this.notificacao.erro(x) });
  }
}
