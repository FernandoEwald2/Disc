import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { Empresa } from '../../core/models';
import { NotificacaoService } from '../../core/notificacao.service';
import { BadgeAtivo } from '../../shared/badges';
import { ConfirmacaoService } from '../../shared/confirmacao';
import { Modal } from '../../shared/modal';

@Component({
  selector: 'app-empresas',
  imports: [FormsModule, Modal, BadgeAtivo],
  template: `
    <div class="d-flex justify-content-between align-items-center mb-3 gap-2 flex-wrap">
      <h1 class="pagina-titulo">Empresas</h1>
      <button class="btn btn-primary btn-sm" (click)="abrir()"><i class="bi bi-plus-lg"></i> Nova empresa</button>
    </div>
    <div class="card mb-3"><div class="card-body row g-2">
      <div class="col-8 col-md-6"><input class="form-control form-control-sm" placeholder="Buscar por nome ou CNPJ" [(ngModel)]="busca" (ngModelChange)="buscarComAtraso()" /></div>
      <div class="col-4 col-md-2">
        <select class="form-select form-select-sm" [(ngModel)]="filtroAtivo" (ngModelChange)="carregar()">
          <option value="true">Ativas</option><option value="false">Inativas</option><option value="">Todas</option>
        </select>
      </div>
    </div></div>
    <div class="card"><div class="card-body">
      <div class="table-responsive">
        <table class="table table-hover mb-0">
          <thead><tr><th>Nome</th><th class="d-none d-md-table-cell">CNPJ</th><th class="d-none d-sm-table-cell text-center">Deptos.</th><th class="d-none d-sm-table-cell text-center">Colab.</th><th>Status</th><th class="text-end">Ações</th></tr></thead>
          <tbody>
            @for (e of itens(); track e.id) {
              <tr>
                <td class="fw-semibold">{{ e.nome }}</td>
                <td class="d-none d-md-table-cell">{{ e.cnpj || '—' }}</td>
                <td class="d-none d-sm-table-cell text-center">{{ e.totalDepartamentos }}</td>
                <td class="d-none d-sm-table-cell text-center">{{ e.totalColaboradores }}</td>
                <td><app-badge-ativo [ativo]="e.ativo" /></td>
                <td class="text-end text-nowrap">
                  <button class="btn btn-sm btn-primary btn-icone me-1" title="Editar" (click)="abrir(e)"><i class="bi bi-pencil"></i></button>
                  <button class="btn btn-sm btn-icone" [class]="e.ativo ? 'btn-danger' : 'btn-success'" [title]="e.ativo ? 'Inativar' : 'Ativar'" (click)="alternar(e)"><i class="bi" [class]="e.ativo ? 'bi-slash-circle' : 'bi-check-circle'"></i></button>
                </td>
              </tr>
            } @empty { <tr><td colspan="6" class="text-center text-body-secondary py-4">Nenhuma empresa.</td></tr> }
          </tbody>
        </table>
      </div>
    </div></div>

    <app-modal [aberto]="aberto()" [titulo]="editId ? 'Editar empresa' : 'Nova empresa'" (fechar)="aberto.set(false)">
      <form #f="ngForm" (ngSubmit)="salvar()" class="d-contents">
        <div class="modal-body">
          <label class="form-label small" for="nome">Nome *</label>
          <input id="nome" name="nome" class="form-control mb-3" [(ngModel)]="form.nome" required maxlength="150" />
          <label class="form-label small" for="cnpj">CNPJ</label>
          <input id="cnpj" name="cnpj" class="form-control" inputmode="numeric" [(ngModel)]="form.cnpj" maxlength="18" placeholder="00.000.000/0000-00" />
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-outline-secondary" (click)="aberto.set(false)">Cancelar</button>
          <button class="btn btn-primary" [disabled]="f.invalid">Salvar</button>
        </div>
      </form>
    </app-modal>
  `,
})
export class Empresas {
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  private confirmacao = inject(ConfirmacaoService);
  protected itens = signal<Empresa[]>([]);
  protected busca = '';
  protected filtroAtivo = 'true';
  protected aberto = signal(false);
  protected editId: string | null = null;
  protected form = { nome: '', cnpj: '' as string | null };
  private timer?: ReturnType<typeof setTimeout>;

  constructor() { this.carregar(); }

  carregar() {
    this.api.empresas({ busca: this.busca, ativo: this.filtroAtivo })
      .subscribe({ next: (e) => this.itens.set(e), error: (e) => this.notificacao.erro(e) });
  }

  buscarComAtraso() { clearTimeout(this.timer); this.timer = setTimeout(() => this.carregar(), 350); }

  abrir(e?: Empresa) {
    this.editId = e?.id ?? null;
    this.form = { nome: e?.nome ?? '', cnpj: e?.cnpj ?? '' };
    this.aberto.set(true);
  }

  salvar() {
    const req = this.editId ? this.api.atualizarEmpresa(this.editId, this.form) : this.api.criarEmpresa(this.form);
    req.subscribe({
      next: () => { this.notificacao.sucesso('Empresa salva.'); this.aberto.set(false); this.carregar(); },
      error: (e) => this.notificacao.erro(e),
    });
  }

  async alternar(e: Empresa) {
    if (e.ativo && !(await this.confirmacao.perguntar(`Inativar a empresa ${e.nome}?`, { botao: 'Inativar', perigo: true }))) return;
    this.api.statusEmpresa(e.id, !e.ativo).subscribe({ next: () => this.carregar(), error: (x) => this.notificacao.erro(x) });
  }
}
