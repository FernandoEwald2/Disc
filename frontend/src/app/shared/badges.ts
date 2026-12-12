import { Component, computed, input } from '@angular/core';
import { NOMES_FATORES, PERFIL_EQUILIBRADO, StatusAvaliacao } from '../core/models';

/** Cor da barra de aderência: 50 é o resultado de quem não tem traço marcante. */
export const corAderencia = (valor: number) => (valor >= 75 ? 'bg-success' : valor >= 50 ? 'bg-warning' : 'bg-danger');

@Component({
  selector: 'app-badge-perfil',
  template: `
    @if (perfil()) {
      <span class="badge-perfil fator-{{ perfil()![0] }}" [title]="titulo()">{{ perfil() }}</span>
    } @else {
      <span class="text-body-secondary">—</span>
    }
  `,
})
export class BadgePerfil {
  perfil = input<string | null | undefined>();
  protected titulo = computed(() => this.perfil() === PERFIL_EQUILIBRADO
    ? 'Equilibrado: nenhum fator predomina'
    : [...(this.perfil() ?? '')].map((f) => NOMES_FATORES[f]).join(' + '));
}

@Component({
  selector: 'app-badge-status',
  template: `<span class="badge {{ classe() }}">{{ texto() }}</span>`,
})
export class BadgeStatus {
  status = input.required<StatusAvaliacao>();
  protected classe = computed(() => ({
    Pendente: 'text-bg-warning',
    Concluida: 'text-bg-success',
    Cancelada: 'text-bg-secondary',
    Expirada: 'text-bg-danger',
  })[this.status()]);
  protected texto = computed(() => (this.status() === 'Concluida' ? 'Concluída' : this.status()));
}

@Component({
  selector: 'app-badge-ativo',
  template: `<span class="badge" [class]="ativo() ? 'text-bg-success' : 'text-bg-secondary'">{{ ativo() ? 'Ativo' : 'Inativo' }}</span>`,
})
export class BadgeAtivo {
  ativo = input.required<boolean>();
}
