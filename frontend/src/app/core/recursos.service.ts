import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';

/** O que está configurado nesta instalação. Sem SMTP, as telas escondem o envio de e-mail pelo sistema. */
@Injectable({ providedIn: 'root' })
export class RecursosService {
  readonly email = signal(false);

  constructor() {
    inject(HttpClient).get<{ email: boolean }>('/api/auth/recursos').subscribe({ next: (r) => this.email.set(r.email), error: () => {} });
  }
}
