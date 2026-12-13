import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { NotificacaoService } from '../../core/notificacao.service';

/** Cria a nova senha com o código recebido por e-mail, que vem no fragmento do endereço (#codigo). */
@Component({
  selector: 'app-redefinir-senha',
  imports: [FormsModule, RouterLink],
  template: `
    <main class="fundo-acesso">
      <div class="card w-100" style="max-width: 400px">
        <div class="card-body p-4">
          <h1 class="h5 mb-3">Criar nova senha</h1>
          @if (!token) {
            <div class="alert alert-warning small">Link incompleto. Abra o endereço exatamente como veio no e-mail.</div>
          } @else {
            <form #f="ngForm" (ngSubmit)="salvar()">
              <label class="form-label" for="nova">Nova senha</label>
              <input id="nova" name="nova" type="password" class="form-control" [(ngModel)]="nova" required minlength="8" autocomplete="new-password" />
              <div class="form-text mb-3">Mínimo de 8 caracteres, com letras e números.</div>
              <label class="form-label" for="confirma">Confirmar nova senha</label>
              <input id="confirma" name="confirma" type="password" class="form-control mb-3" [(ngModel)]="confirma" required autocomplete="new-password" />
              @if (erro()) { <div class="alert alert-danger py-2 small">{{ erro() }}</div> }
              <button class="btn btn-primary w-100" [disabled]="f.invalid || salvando()">Salvar nova senha</button>
            </form>
          }
          <div class="d-flex justify-content-between small mt-3">
            <a routerLink="/login">Voltar ao login</a>
            <a routerLink="/recuperar-senha">Pedir novo link</a>
          </div>
        </div>
      </div>
    </main>
  `,
})
export class RedefinirSenha {
  private api = inject(ApiService);
  private router = inject(Router);
  private notificacao = inject(NotificacaoService);
  protected readonly token = inject(ActivatedRoute).snapshot.fragment ?? '';
  protected nova = '';
  protected confirma = '';
  protected salvando = signal(false);
  protected erro = signal('');

  salvar() {
    if (this.nova !== this.confirma) {
      this.erro.set('A confirmação não confere com a nova senha.');
      return;
    }
    this.salvando.set(true);
    this.erro.set('');
    this.api.redefinirSenha(this.token, this.nova).subscribe({
      next: () => {
        this.notificacao.sucesso('Senha alterada. Entre com a nova senha.');
        this.router.navigate(['/login'], { replaceUrl: true });
      },
      error: (e) => {
        this.erro.set(NotificacaoService.mensagem(e));
        this.salvando.set(false);
      },
    });
  }
}
