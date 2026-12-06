import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Confirmacao } from './shared/confirmacao';
import { Notificacoes } from './shared/notificacoes';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Notificacoes, Confirmacao],
  template: `<router-outlet /><app-notificacoes /><app-confirmacao />`,
})
export class App {}
