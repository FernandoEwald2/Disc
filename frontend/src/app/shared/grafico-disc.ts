import { Component, input } from '@angular/core';
import { FatorResultado } from '../core/models';

/** Gráfico de barras dos 4 fatores DISC (CSS puro, sem biblioteca). */
@Component({
  selector: 'app-grafico-disc',
  template: `
    @for (f of fatores(); track f.fator) {
      <div class="mb-3 fator-{{ f.fator }}">
        <div class="d-flex justify-content-between small mb-1">
          <span class="fw-semibold"><span class="badge-perfil me-2" style="min-width:1.8rem">{{ f.fator }}</span>{{ f.nome }}</span>
          <span class="text-body-secondary">{{ f.percentual }}%</span>
        </div>
        <div class="progress" style="height: 14px" role="progressbar" [attr.aria-valuenow]="f.percentual" aria-valuemin="0" aria-valuemax="100">
          <div class="progress-bar" [style.width.%]="f.percentual" style="background: var(--cor)"></div>
        </div>
      </div>
    }
  `,
})
export class GraficoDisc {
  fatores = input.required<FatorResultado[]>();
}
