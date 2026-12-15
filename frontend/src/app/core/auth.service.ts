import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { LoginResponse } from './models';

const CHAVE = 'disc.sessao';

/** Sessão do usuário logado. Guarda apenas token, nome e perfis (nada sensível além do token). */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  readonly sessao = signal<LoginResponse | null>(this.carregar());
  readonly logado = computed(() => this.sessao() !== null);
  readonly nome = computed(() => this.sessao()?.nome ?? '');
  readonly ehAdmin = computed(() => this.temPerfil('admin'));

  get token(): string | null {
    return this.sessao()?.token ?? null;
  }

  temPerfil(...perfis: string[]): boolean {
    const atuais = this.sessao()?.perfis ?? [];
    return perfis.some((p) => atuais.includes(p));
  }

  login(login: string, senha: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>('/api/auth/login', { login, senha }).pipe(tap((sessao) => this.guardar(sessao)));
  }

  /** Troca a senha; a API encerra os outros logins e devolve um novo para este navegador. */
  alterarSenha(senhaAtual: string, novaSenha: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>('/api/auth/alterar-senha', { senhaAtual, novaSenha }).pipe(tap((sessao) => this.guardar(sessao)));
  }

  private guardar(sessao: LoginResponse) {
    localStorage.setItem(CHAVE, JSON.stringify(sessao));
    this.sessao.set(sessao);
  }

  logout(): void {
    localStorage.removeItem(CHAVE);
    this.sessao.set(null);
    this.router.navigate(['/login']);
  }

  private carregar(): LoginResponse | null {
    try {
      const sessao = JSON.parse(localStorage.getItem(CHAVE) ?? 'null') as LoginResponse | null;
      return sessao && new Date(sessao.expiraEm) > new Date() ? sessao : null;
    } catch {
      return null;
    }
  }
}
