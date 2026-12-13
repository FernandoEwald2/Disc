import { Routes } from '@angular/router';
import { authGuard, perfilGuard } from './core/guards';

const RH = { perfis: ['admin', 'rh'] };
const ADMIN = { perfis: ['admin'] };

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'painel' },
  { path: 'login', loadComponent: () => import('./features/auth/login').then((m) => m.Login) },
  { path: 'recuperar-senha', loadComponent: () => import('./features/auth/recuperar-senha').then((m) => m.RecuperarSenha) },
  { path: 'redefinir-senha', loadComponent: () => import('./features/auth/redefinir-senha').then((m) => m.RedefinirSenha) },
  // Rota pública: o colaborador responde o questionário pelo link recebido
  { path: 'responder/:token', loadComponent: () => import('./features/questionario/questionario').then((m) => m.QuestionarioPage) },
  {
    path: 'painel',
    canActivate: [authGuard],
    loadComponent: () => import('./features/layout/layout').then((m) => m.Layout),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', canActivate: [perfilGuard], data: RH, loadComponent: () => import('./features/dashboard/dashboard').then((m) => m.DashboardPage) },
      { path: 'colaboradores', canActivate: [perfilGuard], data: RH, loadComponent: () => import('./features/colaboradores/colaboradores').then((m) => m.Colaboradores) },
      { path: 'avaliacoes', canActivate: [perfilGuard], data: RH, loadComponent: () => import('./features/avaliacoes/avaliacoes').then((m) => m.Avaliacoes) },
      { path: 'avaliacoes/:id', canActivate: [perfilGuard], data: RH, loadComponent: () => import('./features/avaliacoes/avaliacao-detalhe').then((m) => m.AvaliacaoDetalhePage) },
      { path: 'cargos', canActivate: [perfilGuard], data: RH, loadComponent: () => import('./features/cargos/cargos').then((m) => m.Cargos) },
      { path: 'cargos/:id', canActivate: [perfilGuard], data: RH, loadComponent: () => import('./features/cargos/cargo-ranking').then((m) => m.CargoRanking) },
      { path: 'empresas', canActivate: [perfilGuard], data: RH, loadComponent: () => import('./features/empresas/empresas').then((m) => m.Empresas) },
      { path: 'departamentos', canActivate: [perfilGuard], data: RH, loadComponent: () => import('./features/departamentos/departamentos').then((m) => m.Departamentos) },
      { path: 'usuarios', canActivate: [perfilGuard], data: ADMIN, loadComponent: () => import('./features/usuarios/usuarios').then((m) => m.Usuarios) },
      { path: 'perfis', canActivate: [perfilGuard], data: ADMIN, loadComponent: () => import('./features/perfis/perfis').then((m) => m.Perfis) },
      { path: 'conta', loadComponent: () => import('./features/auth/conta').then((m) => m.Conta) },
    ],
  },
  { path: '**', redirectTo: 'painel' },
];
