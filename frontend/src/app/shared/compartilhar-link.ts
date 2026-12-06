import { Component, computed, inject, input } from '@angular/core';
import { NotificacaoService } from '../core/notificacao.service';

/**
 * Exibe o link público da avaliação com opções de copiar e enviar por WhatsApp / e-mail.
 * A cópia tem alternativa para HTTP sem HTTPS (ex.: acesso pela rede local no celular).
 */
@Component({
  selector: 'app-compartilhar-link',
  template: `
    <label class="form-label small text-body-secondary mb-1">Link para o colaborador responder</label>
    <div class="input-group mb-2">
      <input class="form-control form-control-sm" [value]="link()" readonly (focus)="$any($event.target).select()" />
      <button class="btn btn-sm btn-outline-primary" type="button" (click)="copiar()"><i class="bi bi-clipboard"></i> Copiar</button>
    </div>
    <div class="d-flex flex-wrap gap-2">
      <a class="btn btn-sm btn-success" target="_blank" rel="noopener" [href]="whatsapp()"><i class="bi bi-whatsapp"></i> WhatsApp</a>
      <a class="btn btn-sm btn-outline-secondary" [href]="email()"><i class="bi bi-envelope"></i> E-mail</a>
    </div>
  `,
})
export class CompartilharLink {
  token = input.required<string>();
  nome = input('');
  emailDestino = input('');
  private notificacao = inject(NotificacaoService);

  protected link = computed(() => `${location.origin}/responder/${this.token()}`);
  private mensagem = computed(() =>
    `Olá ${this.nome().split(' ')[0]}! Por favor, responda a avaliação de perfil comportamental (DISC). Leva cerca de 10 minutos: ${this.link()}`,
  );
  protected whatsapp = computed(() => `https://wa.me/?text=${encodeURIComponent(this.mensagem())}`);
  protected email = computed(() =>
    `mailto:${this.emailDestino()}?subject=${encodeURIComponent('Avaliação de perfil DISC')}&body=${encodeURIComponent(this.mensagem())}`,
  );

  async copiar() {
    try {
      if (navigator.clipboard && isSecureContext) {
        await navigator.clipboard.writeText(this.link());
      } else {
        const campo = document.createElement('textarea');
        campo.value = this.link();
        document.body.appendChild(campo);
        campo.select();
        document.execCommand('copy');
        campo.remove();
      }
      this.notificacao.sucesso('Link copiado.');
    } catch {
      this.notificacao.info('Selecione o link e copie manualmente.');
    }
  }
}
