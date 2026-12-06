import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { NotificacaoService } from '../../core/notificacao.service';

@Component({
  selector: 'app-conta',
  imports: [FormsModule],
  template: `
    <h1 class="pagina-titulo mb-3">Minha conta</h1>
    <div class="card" style="max-width: 480px">
      <div class="card-body">
        <p class="mb-1"><strong>{{ auth.sessao()?.nome }}</strong></p>
        <p class="text-body-secondary small">Login: {{ auth.sessao()?.login }} · Perfis: {{ auth.sessao()?.perfis?.join(', ') }}</p>
        <hr />
        <h2 class="h6">Alterar senha</h2>
        <form #f="ngForm" (ngSubmit)="salvar()">
          <div class="mb-2">
            <label class="form-label small" for="atual">Senha atual</label>
            <input id="atual" name="atual" type="password" class="form-control" [(ngModel)]="atual" required autocomplete="current-password" />
          </div>
          <div class="mb-2">
            <label class="form-label small" for="nova">Nova senha</label>
            <input id="nova" name="nova" type="password" class="form-control" [(ngModel)]="nova" required minlength="8" autocomplete="new-password" />
            <div class="form-text">Mínimo de 8 caracteres, com letras e números.</div>
          </div>
          <div class="mb-3">
            <label class="form-label small" for="confirma">Confirmar nova senha</label>
            <input id="confirma" name="confirma" type="password" class="form-control" [(ngModel)]="confirma" required autocomplete="new-password" />
          </div>
          <button class="btn btn-primary" [disabled]="f.invalid || salvando()">Alterar senha</button>
        </form>
      </div>
    </div>
  `,
})
export class Conta {
  protected auth = inject(AuthService);
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  protected atual = '';
  protected nova = '';
  protected confirma = '';
  protected salvando = signal(false);

  salvar() {
    if (this.nova !== this.confirma) {
      this.notificacao.info('A confirmação não confere com a nova senha.');
      return;
    }
    this.salvando.set(true);
    this.api.alterarSenha(this.atual, this.nova).subscribe({
      next: () => {
        this.notificacao.sucesso('Senha alterada.');
        this.atual = this.nova = this.confirma = '';
        this.salvando.set(false);
      },
      error: (e) => {
        this.notificacao.erro(e);
        this.salvando.set(false);
      },
    });
  }
}
