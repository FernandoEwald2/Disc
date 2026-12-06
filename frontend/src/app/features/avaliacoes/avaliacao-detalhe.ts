import { DatePipe } from '@angular/common';
import { Component, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { AvaliacaoDetalhe } from '../../core/models';
import { NotificacaoService } from '../../core/notificacao.service';
import { BadgePerfil, BadgeStatus } from '../../shared/badges';
import { CompartilharLink } from '../../shared/compartilhar-link';
import { GraficoDisc } from '../../shared/grafico-disc';

/** Relatório do perfil DISC (pode ser impresso / salvo em PDF). */
@Component({
  selector: 'app-avaliacao-detalhe',
  imports: [DatePipe, RouterLink, GraficoDisc, BadgePerfil, BadgeStatus, CompartilharLink],
  template: `
    <div class="d-flex justify-content-between align-items-center mb-3 gap-2 nao-imprimir">
      <a class="btn btn-sm btn-outline-secondary" routerLink="../"><i class="bi bi-arrow-left"></i> Voltar</a>
      @if (dados()?.resultado) {
        <button class="btn btn-sm btn-primary" (click)="imprimir()"><i class="bi bi-printer"></i> Imprimir / PDF</button>
      }
    </div>

    @if (dados(); as d) {
      <div class="card mb-3">
        <div class="card-body d-flex flex-wrap gap-3 align-items-center">
          <app-badge-perfil [perfil]="d.avaliacao.perfil" />
          <div class="flex-grow-1">
            <h1 class="h5 mb-0">{{ d.avaliacao.colaboradorNome }}</h1>
            <small class="text-body-secondary">
              {{ d.avaliacao.cargo || 'Sem cargo' }} · {{ d.avaliacao.departamentoNome || 'Sem departamento' }} · {{ d.avaliacao.empresaNome }}
            </small>
          </div>
          <div class="text-end small">
            <app-badge-status [status]="d.avaliacao.status" /><br />
            @if (d.avaliacao.concluidaEm) {
              <span class="text-body-secondary">Respondida em {{ d.avaliacao.concluidaEm | date: 'dd/MM/yyyy HH:mm' }}</span>
            } @else {
              <span class="text-body-secondary">Válida até {{ d.avaliacao.expiraEm | date: 'dd/MM/yyyy' }}</span>
            }
          </div>
        </div>
      </div>

      @if (d.resultado; as r) {
        <div class="row g-3">
          <div class="col-lg-5">
            <div class="card h-100">
              <div class="card-body">
                <h2 class="h6 mb-3">Intensidade dos fatores</h2>
                <app-grafico-disc [fatores]="r.fatores" />
                <small class="text-body-secondary">50% equivale a uma intensidade média do fator.</small>
              </div>
            </div>
          </div>
          <div class="col-lg-7">
            <div class="card h-100">
              <div class="card-body">
                <h2 class="h5 fator-{{ r.perfil[0] }}" style="color: var(--cor)">{{ r.titulo }}</h2>
                <p class="mb-3">{{ r.resumo }}</p>
                <h3 class="h6">Ambiente ideal</h3>
                <p class="mb-0">{{ r.ambienteIdeal }}</p>
              </div>
            </div>
          </div>
          @for (bloco of [
            { titulo: 'Pontos fortes', icone: 'bi-star', itens: r.pontosFortes, cor: 'text-success' },
            { titulo: 'Pontos de atenção', icone: 'bi-exclamation-triangle', itens: r.pontosAtencao, cor: 'text-warning' },
            { titulo: 'Como se comunicar', icone: 'bi-chat-dots', itens: r.comoComunicar, cor: 'text-primary' },
            { titulo: 'O que motiva', icone: 'bi-lightning-charge', itens: r.motivadores, cor: 'text-danger' }
          ]; track bloco.titulo) {
            <div class="col-md-6">
              <div class="card h-100">
                <div class="card-body">
                  <h3 class="h6"><i class="bi {{ bloco.icone }} {{ bloco.cor }} me-2"></i>{{ bloco.titulo }}</h3>
                  <ul class="mb-0 ps-3">
                    @for (item of bloco.itens; track item) { <li>{{ item }}</li> }
                  </ul>
                </div>
              </div>
            </div>
          }
          <div class="col-12">
            <p class="small text-body-secondary mb-0">
              O DISC descreve tendências de comportamento e não mede competência, inteligência ou caráter.
              Use o resultado como apoio a conversas de desenvolvimento, nunca como critério único de decisão.
            </p>
          </div>
        </div>
      } @else if (d.avaliacao.status === 'Pendente') {
        <div class="card"><div class="card-body">
          <p>O colaborador ainda não respondeu.</p>
          <app-compartilhar-link [token]="d.avaliacao.token" [nome]="d.avaliacao.colaboradorNome" [emailDestino]="d.avaliacao.colaboradorEmail" />
        </div></div>
      } @else {
        <div class="alert alert-secondary">Esta avaliação não possui resultado.</div>
      }
    }
  `,
})
export class AvaliacaoDetalhePage {
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  readonly id = input.required<string>();
  protected dados = signal<AvaliacaoDetalhe | null>(null);

  ngOnInit() {
    this.api.avaliacao(this.id()).subscribe({ next: (d) => this.dados.set(d), error: (e) => this.notificacao.erro(e) });
  }

  imprimir() {
    window.print();
  }
}
