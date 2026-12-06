import { Component, computed, input, output } from '@angular/core';

@Component({
  selector: 'app-paginacao',
  template: `
    @if (totalPaginas() > 1) {
      <nav class="d-flex flex-wrap justify-content-between align-items-center gap-2 mt-3">
        <small class="text-body-secondary">{{ total() }} registro(s)</small>
        <ul class="pagination pagination-sm mb-0">
          <li class="page-item" [class.disabled]="pagina() <= 1">
            <button class="page-link" (click)="mudar.emit(pagina() - 1)" aria-label="Anterior">&laquo;</button>
          </li>
          @for (p of paginas(); track p) {
            <li class="page-item" [class.active]="p === pagina()">
              <button class="page-link" (click)="mudar.emit(p)">{{ p }}</button>
            </li>
          }
          <li class="page-item" [class.disabled]="pagina() >= totalPaginas()">
            <button class="page-link" (click)="mudar.emit(pagina() + 1)" aria-label="Próxima">&raquo;</button>
          </li>
        </ul>
      </nav>
    } @else if (total() > 0) {
      <small class="text-body-secondary d-block mt-3">{{ total() }} registro(s)</small>
    }
  `,
})
export class Paginacao {
  pagina = input.required<number>();
  totalPaginas = input.required<number>();
  total = input(0);
  mudar = output<number>();

  /** Mostra no máximo 5 páginas ao redor da atual. */
  protected paginas = computed(() => {
    const inicio = Math.max(1, Math.min(this.pagina() - 2, this.totalPaginas() - 4));
    const fim = Math.min(this.totalPaginas(), inicio + 4);
    return Array.from({ length: fim - inicio + 1 }, (_, i) => inicio + i);
  });
}
