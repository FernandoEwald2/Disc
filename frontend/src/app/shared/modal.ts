import { Component, input, output } from '@angular/core';

/** Modal controlado pelo Angular. Use [aberto] e (fechar). */
@Component({
  selector: 'app-modal',
  host: { '(document:keydown.escape)': 'aberto() && fechar.emit()' },
  template: `
    @if (aberto()) {
      <div class="modal modal-aberto" tabindex="-1" role="dialog" (click)="fechar.emit()">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable modal-fullscreen-sm-down" [class]="tamanho()" (click)="$event.stopPropagation()">
          <div class="modal-content">
            <div class="modal-header">
              <h5 class="modal-title">{{ titulo() }}</h5>
              <button type="button" class="btn-close" aria-label="Fechar" (click)="fechar.emit()"></button>
            </div>
            <ng-content />
          </div>
        </div>
      </div>
    }
  `,
})
export class Modal {
  aberto = input(false);
  titulo = input('');
  tamanho = input<'' | 'modal-lg' | 'modal-sm'>('');
  fechar = output<void>();
}
