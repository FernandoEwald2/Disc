import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { NotificacaoService } from '../../core/notificacao.service';
import { RecursosService } from '../../core/recursos.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule, RouterLink],
  template: `
    <main class="fundo-acesso">
      <div class="card w-100" style="max-width: 400px">
        <div class="card-body p-4">
          <div class="text-center mb-4">
            <div class="d-inline-flex gap-1 mb-2">
              <span class="badge-perfil fator-D">D</span><span class="badge-perfil fator-I">I</span>
              <span class="badge-perfil fator-S">S</span><span class="badge-perfil fator-C">C</span>
            </div>
            <h1 class="h4 mb-0">DISC RH</h1>
            <small class="text-body-secondary">Avaliação de perfil comportamental</small>
          </div>
          <form (ngSubmit)="entrar()" #f="ngForm">
            <div class="mb-3">
              <label class="form-label" for="login">Usuário</label>
              <input id="login" name="login" class="form-control" [(ngModel)]="login" required autocomplete="username" autocapitalize="none" />
            </div>
            <div class="mb-3">
              <label class="form-label" for="senha">Senha</label>
              <div class="input-group">
                <input id="senha" name="senha" class="form-control" [type]="mostrarSenha() ? 'text' : 'password'" [(ngModel)]="senha" required autocomplete="current-password" />
                <button type="button" class="btn btn-outline-secondary" (click)="mostrarSenha.set(!mostrarSenha())" [attr.aria-label]="mostrarSenha() ? 'Ocultar senha' : 'Mostrar senha'">
                  <i class="bi" [class]="mostrarSenha() ? 'bi-eye-slash' : 'bi-eye'"></i>
                </button>
              </div>
            </div>
            @if (erro()) {
              <div class="alert alert-danger py-2 small">{{ erro() }}</div>
            }
            <button class="btn btn-primary w-100" [disabled]="f.invalid || enviando()">
              @if (enviando()) { <span class="spinner-border spinner-border-sm me-2"></span> }
              Entrar
            </button>
          </form>
          @if (recursos.email()) { <a class="d-block text-center small mt-3" routerLink="/recuperar-senha">Esqueci minha senha</a> }
        </div>
      </div>
    </main>
  `,
})
export class Login {
  private auth = inject(AuthService);
  private router = inject(Router);
  protected recursos = inject(RecursosService);

  protected login = '';
  protected senha = '';
  protected mostrarSenha = signal(false);
  protected enviando = signal(false);
  protected erro = signal('');

  constructor() {
    if (this.auth.logado()) this.router.navigate(['/painel']);
  }

  entrar() {
    this.enviando.set(true);
    this.erro.set('');
    this.auth.login(this.login, this.senha).subscribe({
      next: (s) => this.router.navigate([s.perfis.some((p) => p === 'admin' || p === 'rh') ? '/painel' : '/painel/conta']),
      error: (e) => {
        this.erro.set(NotificacaoService.mensagem(e));
        this.enviando.set(false);
      },
    });
  }
}
