import { DatePipe } from '@angular/common';
import { Component, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { Departamento, NOMES_FATORES, Ranking } from '../../core/models';
import { NotificacaoService } from '../../core/notificacao.service';
import { BadgePerfil } from '../../shared/badges';

/** Pessoas avaliadas ordenadas pela aderência ao perfil ideal de um cargo. */
@Component({
  selector: 'app-cargo-ranking',
  imports: [DatePipe, FormsModule, RouterLink, BadgePerfil],
  styles: `
    .ideal { display: grid; grid-template-columns: repeat(4, 1fr); gap: .5rem; }
    .ideal .barra { height: 4.5rem; display: flex; align-items: end; background: var(--bs-tertiary-bg); border-radius: .35rem; overflow: hidden; }
    .ideal .barra span { width: 100%; background: var(--cor); }
  `,
  template: `
    <div class="mb-3">
      <a class="btn btn-sm btn-outline-secondary" routerLink="/painel/cargos"><i class="bi bi-arrow-left"></i> Cargos</a>
    </div>

    @if (dados(); as d) {
      <div class="card mb-3">
        <div class="card-body row g-3 align-items-center">
          <div class="col-md-7">
            <div class="d-flex align-items-center gap-2 mb-1">
              <app-badge-perfil [perfil]="d.cargo.perfilIdeal" />
              <h1 class="h5 mb-0">{{ d.cargo.nome }}</h1>
            </div>
            <div class="small text-body-secondary">{{ d.cargo.empresaNome || 'Todas as empresas' }}</div>
            @if (d.cargo.descricao) { <p class="small mb-0 mt-2">{{ d.cargo.descricao }}</p> }
          </div>
          <div class="col-md-5">
            <div class="ideal small text-center">
              @for (f of fatoresIdeais(); track f.letra) {
                <div class="fator-{{ f.letra }}">
                  <div class="barra" [title]="f.nome + ': ' + f.valor"><span [style.height.%]="f.valor"></span></div>
                  <div class="fw-semibold mt-1">{{ f.letra }} {{ f.valor }}</div>
                </div>
              }
            </div>
          </div>
        </div>
      </div>

      <div class="card mb-3"><div class="card-body row g-2">
        <div class="col-7 col-md-4">
          <select class="form-select form-select-sm" [(ngModel)]="filtroDepartamento" (ngModelChange)="carregar()" aria-label="Departamento">
            <option value="">Todos os departamentos</option>
            @for (dep of departamentos(); track dep.id) { <option [value]="dep.id">{{ dep.nome }} · {{ dep.empresaNome }}</option> }
          </select>
        </div>
        <div class="col-5 col-md-3">
          <select class="form-select form-select-sm" [(ngModel)]="filtroTipo" (ngModelChange)="carregar()" aria-label="Tipo">
            <option value="">Todos</option><option value="Candidato">Candidatos</option><option value="Colaborador">Colaboradores</option>
          </select>
        </div>
      </div></div>

      <div class="card"><div class="card-body">
        <div class="table-responsive">
          <table class="table table-hover align-middle mb-0">
            <thead><tr><th class="d-none d-sm-table-cell" style="width: 2.5rem">#</th><th>Pessoa</th><th class="d-none d-md-table-cell">Departamento</th><th>Perfil</th><th style="min-width: 7.5rem">Aderência</th></tr></thead>
            <tbody>
              @for (item of d.itens; track item.colaboradorId; let i = $index) {
                <tr>
                  <td class="d-none d-sm-table-cell text-body-secondary">{{ i + 1 }}</td>
                  <td>
                    <a class="fw-semibold" [routerLink]="['/painel/avaliacoes', item.avaliacaoId]">{{ item.nome }}</a>
                    <div class="small text-body-secondary">{{ item.tipo }} · {{ item.concluidaEm | date: 'dd/MM/yy' }}</div>
                  </td>
                  <td class="d-none d-md-table-cell">{{ item.departamentoNome || '—' }}</td>
                  <td><app-badge-perfil [perfil]="item.perfil" /></td>
                  <td>
                    <div class="d-flex align-items-center gap-2">
                      <div class="progress flex-grow-1" style="height: 8px">
                        <div class="progress-bar" [class]="cor(item.aderencia)" [style.width.%]="item.aderencia"></div>
                      </div>
                      <strong class="small" style="width: 2.6rem">{{ item.aderencia }}%</strong>
                    </div>
                  </td>
                </tr>
              } @empty {
                <tr><td colspan="5" class="text-center text-body-secondary py-4">Nenhuma pessoa com avaliação concluída para este cargo.</td></tr>
              }
            </tbody>
          </table>
        </div>
        <p class="small text-body-secondary mt-3 mb-0">
          Aderência = 100 menos a diferença média entre o resultado da pessoa e o perfil ideal, nos quatro fatores.
          Considera a avaliação mais recente de cada pessoa ativa. É um apoio à decisão: combine com entrevista, experiência e competências técnicas.
        </p>
      </div></div>
    }
  `,
})
export class CargoRanking {
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  readonly id = input.required<string>();
  protected dados = signal<Ranking | null>(null);
  protected departamentos = signal<Departamento[]>([]);
  protected filtroDepartamento = '';
  protected filtroTipo = '';

  ngOnInit() {
    this.carregar();
  }

  carregar() {
    this.api.rankingCargo(this.id(), { departamentoId: this.filtroDepartamento, tipo: this.filtroTipo }).subscribe({
      next: (r) => {
        const primeiraCarga = !this.dados();
        this.dados.set(r);
        if (primeiraCarga) this.api.departamentos({ empresaId: r.cargo.empresaId ?? '', ativo: true }).subscribe((d) => this.departamentos.set(d));
      },
      error: (e) => this.notificacao.erro(e),
    });
  }

  protected fatoresIdeais() {
    const c = this.dados()!.cargo;
    return [
      { letra: 'D', nome: NOMES_FATORES['D'], valor: c.idealD },
      { letra: 'I', nome: NOMES_FATORES['I'], valor: c.idealI },
      { letra: 'S', nome: NOMES_FATORES['S'], valor: c.idealS },
      { letra: 'C', nome: NOMES_FATORES['C'], valor: c.idealC },
    ];
  }

  protected cor(valor: number) {
    return valor >= 80 ? 'bg-success' : valor >= 65 ? 'bg-warning' : 'bg-danger';
  }
}
