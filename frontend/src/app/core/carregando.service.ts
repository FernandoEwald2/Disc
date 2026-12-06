import { HttpInterceptorFn } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';

/** Indicador global de carregamento (conta requisições em andamento). */
@Injectable({ providedIn: 'root' })
export class CarregandoService {
  private pendentes = signal(0);
  readonly ativo = computed(() => this.pendentes() > 0);
  iniciar() { this.pendentes.update((n) => n + 1); }
  terminar() { this.pendentes.update((n) => Math.max(0, n - 1)); }
}

export const carregandoInterceptor: HttpInterceptorFn = (req, next) => {
  const carregando = inject(CarregandoService);
  carregando.iniciar();
  return next(req).pipe(finalize(() => carregando.terminar()));
};
