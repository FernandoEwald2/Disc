import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/auth.service';

interface ItemMenu {
  rota: string;
  texto: string;
  icone: string;
  perfis: string[];
}

@Component({
  selector: 'app-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  styles: `
    .sidebar { width: 240px; background: #1f3a5f; }
    .sidebar .nav-link { color: rgba(255,255,255,.75); border-radius: .5rem; display: flex; gap: .65rem; align-items: center; padding: .6rem .8rem; }
    .sidebar .nav-link:hover { color: #fff; background: rgba(255,255,255,.08); }
    .sidebar .nav-link.active { color: #fff; background: rgba(255,255,255,.16); }
    @media (max-width: 991.98px) {
      .sidebar { position: fixed; inset: 0 auto 0 0; z-index: 1045; transform: translateX(-100%); transition: transform .2s; }
      .sidebar.aberta { transform: none; }
    }
  `,
  template: `
    <div class="d-flex min-vh-100">
      <aside class="sidebar d-flex flex-column p-3 text-white flex-shrink-0 nao-imprimir" [class.aberta]="menuAberto()">
        <div class="d-flex align-items-center justify-content-between mb-4">
          <a routerLink="/painel" class="text-white text-decoration-none fw-bold fs-5" (click)="menuAberto.set(false)">
            <i class="bi bi-pie-chart-fill me-2"></i>DISC RH
          </a>
          <button class="btn btn-sm text-white d-lg-none" (click)="menuAberto.set(false)" aria-label="Fechar menu"><i class="bi bi-x-lg"></i></button>
        </div>
        <nav class="nav flex-column gap-1">
          @for (item of menu(); track item.rota) {
            <a class="nav-link" [routerLink]="item.rota" routerLinkActive="active" (click)="menuAberto.set(false)">
              <i class="bi {{ item.icone }}"></i>{{ item.texto }}
            </a>
          }
        </nav>
        <div class="mt-auto pt-3 border-top border-light border-opacity-25 small">
          <a class="nav-link px-2" routerLink="conta" routerLinkActive="active" (click)="menuAberto.set(false)"><i class="bi bi-person-circle"></i>{{ auth.nome() }}</a>
          <button class="nav-link px-2 btn btn-link text-start w-100" (click)="auth.logout()"><i class="bi bi-box-arrow-right"></i>Sair</button>
        </div>
      </aside>

      @if (menuAberto()) {
        <div class="position-fixed top-0 start-0 w-100 h-100 bg-dark bg-opacity-50 d-lg-none" style="z-index: 1040" (click)="menuAberto.set(false)"></div>
      }

      <div class="flex-grow-1 d-flex flex-column" style="min-width: 0">
        <header class="navbar bg-white border-bottom px-3 d-lg-none sticky-top nao-imprimir">
          <button class="btn btn-outline-secondary btn-sm" (click)="menuAberto.set(true)" aria-label="Abrir menu"><i class="bi bi-list fs-5"></i></button>
          <span class="fw-semibold">DISC RH</span>
          <span style="width: 38px"></span>
        </header>
        <main class="p-3 p-md-4 flex-grow-1">
          <router-outlet />
        </main>
      </div>
    </div>
  `,
})
export class Layout {
  protected auth = inject(AuthService);
  protected menuAberto = signal(false);

  private readonly itens: ItemMenu[] = [
    { rota: 'dashboard', texto: 'Dashboard', icone: 'bi-speedometer2', perfis: ['admin', 'rh'] },
    { rota: 'colaboradores', texto: 'Colaboradores', icone: 'bi-people', perfis: ['admin', 'rh'] },
    { rota: 'avaliacoes', texto: 'Avaliações DISC', icone: 'bi-clipboard-check', perfis: ['admin', 'rh'] },
    { rota: 'cargos', texto: 'Cargos e perfil ideal', icone: 'bi-bullseye', perfis: ['admin', 'rh'] },
    { rota: 'empresas', texto: 'Empresas', icone: 'bi-building', perfis: ['admin', 'rh'] },
    { rota: 'departamentos', texto: 'Departamentos', icone: 'bi-diagram-3', perfis: ['admin', 'rh'] },
    { rota: 'usuarios', texto: 'Usuários', icone: 'bi-person-gear', perfis: ['admin'] },
    { rota: 'perfis', texto: 'Perfis de acesso', icone: 'bi-shield-lock', perfis: ['admin'] },
  ];

  protected menu = computed(() => this.itens.filter((i) => this.auth.temPerfil(...i.perfis)));
}
