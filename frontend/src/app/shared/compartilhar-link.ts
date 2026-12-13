import { DatePipe } from '@angular/common';
import { Component, computed, inject, input, linkedSignal, signal } from '@angular/core';
import { ApiService } from '../core/api.service';
import { Avaliacao } from '../core/models';
import { NotificacaoService } from '../core/notificacao.service';
import { RecursosService } from '../core/recursos.service';

/**
 * Exibe o link público da avaliação com opções de copiar e enviar por WhatsApp / e-mail.
 * Com o SMTP configurado, o e-mail sai pelo sistema; sem ele, abre o programa de e-mail do computador.
 * A cópia tem alternativa para HTTP sem HTTPS (ex.: acesso pela rede local no celular).
 */
@Component({
  selector: 'app-compartilhar-link',
  imports: [DatePipe],
  template: `
    <label class="form-label small text-body-secondary mb-1">Link para o colaborador responder</label>
    <div class="input-group mb-2">
      <input class="form-control form-control-sm" [value]="link()" readonly (focus)="$any($event.target).select()" />
      <button class="btn btn-sm btn-outline-primary" type="button" (click)="copiar()"><i class="bi bi-clipboard"></i> Copiar</button>
    </div>
    <div class="d-flex flex-wrap gap-2">
      <a class="btn btn-sm btn-success" target="_blank" rel="noopener" [href]="whatsapp()"><i class="bi bi-whatsapp"></i> WhatsApp</a>
      @if (recursos.email()) {
        <button class="btn btn-sm btn-primary" type="button" [disabled]="enviando()" (click)="enviarEmail()">
          <i class="bi bi-envelope"></i> {{ conviteEm() ? 'Reenviar e-mail' : 'Enviar por e-mail' }}
        </button>
      } @else {
        <a class="btn btn-sm btn-outline-secondary" [href]="email()"><i class="bi bi-envelope"></i> E-mail</a>
      }
    </div>
    @if (conviteEm(); as em) {
      <div class="small text-body-secondary mt-2">
        <i class="bi bi-check2"></i> Convite enviado para {{ avaliacao().colaboradorEmail }} em {{ em | date: 'dd/MM/yy HH:mm' }}
        @if (avaliacao().lembreteEnviadoEm) { · lembrete em {{ avaliacao().lembreteEnviadoEm | date: 'dd/MM/yy HH:mm' }} }
      </div>
    }
  `,
})
export class CompartilharLink {
  readonly avaliacao = input.required<Avaliacao>();
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  protected recursos = inject(RecursosService);
  protected enviando = signal(false);
  protected conviteEm = linkedSignal(() => this.avaliacao().conviteEnviadoEm);

  protected link = computed(() => `${location.origin}/responder/${this.avaliacao().token}`);
  private mensagem = computed(() =>
    `Olá ${this.avaliacao().colaboradorNome.split(' ')[0]}! Por favor, responda a avaliação de perfil comportamental (DISC). Leva cerca de 10 minutos: ${this.link()}`,
  );
  protected whatsapp = computed(() => `https://wa.me/?text=${encodeURIComponent(this.mensagem())}`);
  protected email = computed(() =>
    `mailto:${this.avaliacao().colaboradorEmail}?subject=${encodeURIComponent('Avaliação de perfil DISC')}&body=${encodeURIComponent(this.mensagem())}`,
  );

  enviarEmail() {
    this.enviando.set(true);
    this.api.enviarConvite(this.avaliacao().id).subscribe({
      next: (a) => {
        this.conviteEm.set(a.conviteEnviadoEm);
        this.enviando.set(false);
        this.notificacao.sucesso('Convite enviado por e-mail.');
      },
      error: (e) => {
        this.enviando.set(false);
        this.notificacao.erro(e);
      },
    });
  }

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
