import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { Dashboard } from '../../core/models';
import { NotificacaoService } from '../../core/notificacao.service';
import { BadgePerfil } from '../../shared/badges';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink, DatePipe, BadgePerfil],
  template: `
    <div class="d-flex justify-content-between align-items-center mb-3 gap-2 flex-wrap">
      <h1 class="pagina-titulo">Dashboard</h1>
      <a class="btn btn-primary btn-sm" routerLink="../avaliacoes" [queryParams]="{ nova: 1 }"><i class="bi bi-send"></i> Nova avaliação</a>
    </div>

    @if (dados(); as d) {
      <div class="row g-3 mb-3">
        @for (k of indicadores(); track k.titulo) {
          <div class="col-6 col-xl-3">
            <a class="card h-100 text-decoration-none" [routerLink]="k.link" [queryParams]="k.query">
              <div class="card-body">
                <div class="d-flex justify-content-between align-items-start">
                  <small class="text-body-secondary">{{ k.titulo }}</small>
                  <i class="bi {{ k.icone }} fs-5 text-primary"></i>
                </div>
                <div class="fs-3 fw-semibold text-body">{{ k.valor }}</div>
              </div>
            </a>
          </div>
        }
      </div>

      <div class="row g-3">
        <div class="col-lg-5">
          <div class="card h-100">
            <div class="card-body">
              <h2 class="h6 mb-3">Perfis predominantes</h2>
              @if (totalAvaliados() === 0) {
                <p class="text-body-secondary small mb-0">Nenhuma avaliação concluída ainda.</p>
              } @else {
                @for (p of d.distribuicaoPerfis; track p.fator) {
                  <div class="mb-3 fator-{{ p.fator }}">
                    <div class="d-flex justify-content-between small mb-1">
                      <span><span class="badge-perfil me-2" style="min-width:1.8rem">{{ p.fator }}</span>{{ p.nome }}</span>
                      <span class="text-body-secondary">{{ p.total }} ({{ percentual(p.total) }}%)</span>
                    </div>
                    <div class="progress" style="height: 10px">
                      <div class="progress-bar" [style.width.%]="percentual(p.total)" style="background: var(--cor)"></div>
                    </div>
                  </div>
                }
                <small class="text-body-secondary">Considera a avaliação mais recente de cada colaborador ativo.</small>
              }
            </div>
          </div>
        </div>

        <div class="col-lg-7">
          <div class="card h-100">
            <div class="card-body">
              <h2 class="h6 mb-3">Composição por departamento</h2>
              @if (d.porDepartamento.length === 0) {
                <p class="text-body-secondary small mb-0">Sem dados.</p>
              } @else {
                @for (dep of d.porDepartamento; track dep.departamento + dep.empresa) {
                  <div class="mb-3">
                    <div class="d-flex justify-content-between small mb-1">
                      <span class="fw-semibold text-truncate">{{ dep.departamento }} <span class="text-body-secondary fw-normal">· {{ dep.empresa }}</span></span>
                      <span class="text-body-secondary text-nowrap">{{ dep.avaliados }} avaliado(s)</span>
                    </div>
                    <div class="progress-stacked" style="height: 18px">
                      @for (f of [{ k: 'D', v: dep.d }, { k: 'I', v: dep.i }, { k: 'S', v: dep.s }, { k: 'C', v: dep.c }, { k: 'EQ', v: dep.equilibrado }]; track f.k) {
                        @if (f.v > 0) {
                          <div class="progress fator-{{ f.k }}" [style.width.%]="(f.v / dep.avaliados) * 100" [title]="f.k + ': ' + f.v">
                            <div class="progress-bar small" style="background: var(--cor)">{{ f.k }}</div>
                          </div>
                        }
                      }
                    </div>
                  </div>
                }
              }
            </div>
          </div>
        </div>

        <div class="col-12">
          <div class="card">
            <div class="card-body">
              <h2 class="h6 mb-3">Últimas avaliações concluídas</h2>
              @if (d.ultimasConcluidas.length === 0) {
                <p class="text-body-secondary small mb-0">Nenhuma ainda. Cadastre um colaborador e gere o link da avaliação.</p>
              } @else {
                <div class="list-group list-group-flush">
                  @for (a of d.ultimasConcluidas; track a.id) {
                    <a class="list-group-item list-group-item-action d-flex align-items-center gap-3 px-0" [routerLink]="['../avaliacoes', a.id]">
                      <app-badge-perfil [perfil]="a.perfil" />
                      <div class="flex-grow-1 text-truncate">
                        <div class="fw-semibold text-truncate">{{ a.colaboradorNome }}</div>
                        <small class="text-body-secondary">{{ a.cargo || 'Sem cargo' }} · {{ a.departamentoNome || a.empresaNome }}</small>
                      </div>
                      <small class="text-body-secondary text-nowrap">{{ a.concluidaEm | date: 'dd/MM/yy' }}</small>
                    </a>
                  }
                </div>
              }
            </div>
          </div>
        </div>
      </div>
    }
  `,
})
export class DashboardPage {
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  protected dados = signal<Dashboard | null>(null);

  protected totalAvaliados = computed(() => this.dados()?.distribuicaoPerfis.reduce((s, p) => s + p.total, 0) ?? 0);

  protected indicadores = computed(() => {
    const d = this.dados();
    if (!d) return [];
    return [
      { titulo: 'Colaboradores ativos', valor: d.colaboradores, icone: 'bi-people', link: '../colaboradores', query: {} },
      { titulo: 'Avaliações pendentes', valor: d.avaliacoesPendentes, icone: 'bi-hourglass-split', link: '../avaliacoes', query: { status: 'Pendente' } },
      { titulo: 'Avaliações concluídas', valor: d.avaliacoesConcluidas, icone: 'bi-check2-circle', link: '../avaliacoes', query: { status: 'Concluida' } },
      { titulo: 'Concluídas (30 dias)', valor: d.concluidasUltimos30Dias, icone: 'bi-calendar-check', link: '../avaliacoes', query: { status: 'Concluida' } },
    ];
  });

  constructor() {
    this.api.dashboard().subscribe({ next: (d) => this.dados.set(d), error: (e) => this.notificacao.erro(e) });
  }

  protected percentual(valor: number) {
    return this.totalAvaliados() ? Math.round((valor / this.totalAvaliados()) * 100) : 0;
  }
}
