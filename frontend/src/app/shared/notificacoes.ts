import { Component, inject } from '@angular/core';
import { CarregandoService } from '../core/carregando.service';
import { NotificacaoService } from '../core/notificacao.service';

/** Toasts + barra de carregamento global. */
@Component({
  selector: 'app-notificacoes',
  template: `
    @if (carregando.ativo()) {
      <div class="progress rounded-0 position-fixed top-0 start-0 w-100 nao-imprimir" style="height: 3px; z-index: 2000">
        <div class="progress-bar progress-bar-striped progress-bar-animated w-100"></div>
      </div>
    }
    <div class="toast-container position-fixed bottom-0 end-0 p-3 nao-imprimir" style="z-index: 2000">
      @for (n of notificacoes.itens(); track n.id) {
        <div class="toast show align-items-center border-0 text-bg-{{ n.tipo }}" role="alert">
          <div class="d-flex">
            <div class="toast-body">{{ n.texto }}</div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" aria-label="Fechar" (click)="notificacoes.fechar(n.id)"></button>
          </div>
        </div>
      }
    </div>
  `,
})
export class Notificacoes {
  protected notificacoes = inject(NotificacaoService);
  protected carregando = inject(CarregandoService);
}
