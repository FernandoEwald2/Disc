import { DatePipe } from '@angular/common';
import { Component, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { AderenciaCargo, AvaliacaoDetalhe } from '../../core/models';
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
          @if (aderencias().length) {
            <div class="col-12">
              <div class="card">
                <div class="card-body">
                  <h3 class="h6 mb-1"><i class="bi bi-bullseye text-primary me-2"></i>Aderência aos cargos</h3>
                  <p class="small text-body-secondary">Quanto o resultado se aproxima do perfil ideal definido para cada cargo.</p>
                  @for (a of aderencias(); track a.cargoId) {
                    <div class="d-flex align-items-center gap-2 mb-2">
                      <div class="flex-grow-1" style="min-width: 0">
                        <div class="d-flex justify-content-between small">
                          <span class="text-truncate">
                            <a [routerLink]="['/painel/cargos', a.cargoId]">{{ a.nome }}</a>
                            <span class="text-body-secondary"> · perfil {{ a.perfilIdeal }}</span>
                          </span>
                          <strong>{{ a.aderencia }}%</strong>
                        </div>
                        <div class="progress" style="height: 8px">
                          <div class="progress-bar" [class]="corAderencia(a.aderencia)" [style.width.%]="a.aderencia"></div>
                        </div>
                      </div>
                    </div>
                  }
                </div>
              </div>
            </div>
          }
          <div class="col-12">
            <div class="alert alert-light border small mb-0">
              <div class="fw-semibold mb-1"><i class="bi bi-info-circle me-1"></i>Sobre este relatório</div>
              <p class="mb-1">
                O questionário é baseado no modelo DISC, mas é uma versão própria e <strong>não é um instrumento psicológico validado
                cientificamente</strong>. Ele descreve tendências de comportamento no trabalho e não mede competência, inteligência ou caráter.
              </p>
              <p class="mb-0">
                Use o resultado como <strong>apoio à decisão, não como diagnóstico</strong>: em conversas de desenvolvimento e
                junto com entrevista e histórico, nunca como critério único para contratar, promover ou desligar.
                @if (d.avaliacao.consentimentoEm) {
                  Termo de consentimento aceito em {{ d.avaliacao.consentimentoEm | date: 'dd/MM/yyyy HH:mm' }}.
                }
              </p>
            </div>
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
  protected aderencias = signal<AderenciaCargo[]>([]);

  ngOnInit() {
    this.api.avaliacao(this.id()).subscribe({
      next: (d) => {
        this.dados.set(d);
        if (d.resultado) this.api.aderenciaAvaliacao(this.id()).subscribe((a) => this.aderencias.set(a));
      },
      error: (e) => this.notificacao.erro(e),
    });
  }

  protected corAderencia(valor: number) {
    return valor >= 80 ? 'bg-success' : valor >= 65 ? 'bg-warning' : 'bg-danger';
  }

  imprimir() {
    window.print();
  }
}
