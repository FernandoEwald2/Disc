import { Component, Injectable, inject, signal } from '@angular/core';
import { Modal } from './modal';

interface Pedido {
  titulo: string;
  mensagem: string;
  botao: string;
  classe: string;
  resolver: (ok: boolean) => void;
}

/** Diálogo de confirmação: `if (await confirmacao.perguntar(...)) { ... }` */
@Injectable({ providedIn: 'root' })
export class ConfirmacaoService {
  readonly pedido = signal<Pedido | null>(null);

  perguntar(mensagem: string, opcoes: { titulo?: string; botao?: string; perigo?: boolean } = {}): Promise<boolean> {
    return new Promise((resolver) =>
      this.pedido.set({
        titulo: opcoes.titulo ?? 'Confirmar',
        mensagem,
        botao: opcoes.botao ?? 'Confirmar',
        classe: opcoes.perigo ? 'btn-danger' : 'btn-primary',
        resolver,
      }),
    );
  }

  responder(ok: boolean) {
    this.pedido()?.resolver(ok);
    this.pedido.set(null);
  }
}

@Component({
  selector: 'app-confirmacao',
  imports: [Modal],
  template: `
    @let p = confirmacao.pedido();
    <app-modal [aberto]="!!p" [titulo]="p?.titulo ?? ''" tamanho="modal-sm" (fechar)="confirmacao.responder(false)">
      <div class="modal-body">{{ p?.mensagem }}</div>
      <div class="modal-footer">
        <button class="btn btn-outline-secondary" (click)="confirmacao.responder(false)">Cancelar</button>
        <button class="btn {{ p?.classe }}" (click)="confirmacao.responder(true)">{{ p?.botao }}</button>
      </div>
    </app-modal>
  `,
})
export class Confirmacao {
  protected confirmacao = inject(ConfirmacaoService);
}
