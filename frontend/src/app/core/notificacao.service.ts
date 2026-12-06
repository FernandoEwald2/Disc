import { HttpErrorResponse } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';

export interface Notificacao {
  id: number;
  tipo: 'success' | 'danger' | 'info';
  texto: string;
}

/** Mensagens rápidas (toasts) exibidas no canto da tela. */
@Injectable({ providedIn: 'root' })
export class NotificacaoService {
  readonly itens = signal<Notificacao[]>([]);
  private seq = 0;

  sucesso(texto: string) { this.mostrar('success', texto); }
  info(texto: string) { this.mostrar('info', texto); }
  erro(erro: unknown) { this.mostrar('danger', NotificacaoService.mensagem(erro)); }

  fechar(id: number) {
    this.itens.update((lista) => lista.filter((n) => n.id !== id));
  }

  private mostrar(tipo: Notificacao['tipo'], texto: string) {
    const id = ++this.seq;
    this.itens.update((lista) => [...lista, { id, tipo, texto }]);
    setTimeout(() => this.fechar(id), tipo === 'danger' ? 6000 : 3500);
  }

  /** Extrai a mensagem amigável de um erro da API (regra de negócio ou validação). */
  static mensagem(erro: unknown): string {
    if (erro instanceof HttpErrorResponse) {
      if (erro.status === 0) return 'Não foi possível conectar ao servidor.';
      if (erro.status === 429) return 'Muitas tentativas. Aguarde um minuto e tente novamente.';
      const corpo = erro.error;
      if (corpo?.mensagem) return corpo.mensagem;
      if (corpo?.errors) return Object.values(corpo.errors as Record<string, string[]>).flat().join(' ');
      if (erro.status === 403) return 'Você não tem permissão para esta ação.';
    }
    return 'Ocorreu um erro inesperado.';
  }
}
