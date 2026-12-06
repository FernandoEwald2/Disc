import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  return auth.logado() || inject(Router).createUrlTree(['/login']);
};

/** Libera a rota apenas para os perfis informados em data.perfis. */
export const perfilGuard: CanActivateFn = (route) => {
  const auth = inject(AuthService);
  const perfis = (route.data['perfis'] as string[] | undefined) ?? [];
  return perfis.length === 0 || auth.temPerfil(...perfis) || inject(Router).createUrlTree(['/painel']);
};
