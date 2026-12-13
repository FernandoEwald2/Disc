import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { NotificacaoService } from '../../core/notificacao.service';

/** Pede o link para criar uma nova senha. */
@Component({
  selector: 'app-recuperar-senha',
  imports: [FormsModule, RouterLink],
  template: `
    <main class="fundo-acesso">
      <div class="card w-100" style="max-width: 400px">
        <div class="card-body p-4">
          <h1 class="h5">Esqueci minha senha</h1>
          @if (enviado()) {
            <p>Se houver uma conta com esses dados, enviamos um e-mail com o link para criar uma nova senha. Ele vale por 30 minutos.</p>
            <p class="small text-body-secondary">Não chegou? Confira a caixa de spam e aguarde 2 minutos antes de pedir de novo.</p>
          } @else {
            <p class="small text-body-secondary">Informe seu usuário ou e-mail. Vamos enviar um link para você criar uma nova senha.</p>
            <form #f="ngForm" (ngSubmit)="enviar()">
              <label class="form-label" for="conta">Usuário ou e-mail</label>
              <input id="conta" name="conta" class="form-control mb-3" [(ngModel)]="conta" required maxlength="150" autocomplete="username" autocapitalize="none" />
              @if (erro()) { <div class="alert alert-danger py-2 small">{{ erro() }}</div> }
              <button class="btn btn-primary w-100" [disabled]="f.invalid || enviando()">Enviar link</button>
            </form>
          }
          <a class="d-block text-center small mt-3" routerLink="/login">Voltar ao login</a>
        </div>
      </div>
    </main>
  `,
})
export class RecuperarSenha {
  private api = inject(ApiService);
  protected conta = '';
  protected enviando = signal(false);
  protected enviado = signal(false);
  protected erro = signal('');

  enviar() {
    this.enviando.set(true);
    this.erro.set('');
    this.api.recuperarSenha(this.conta).subscribe({
      next: () => this.enviado.set(true),
      error: (e) => {
        this.erro.set(NotificacaoService.mensagem(e));
        this.enviando.set(false);
      },
    });
  }
}
