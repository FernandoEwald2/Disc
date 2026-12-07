import { Component, computed, inject, input, signal } from '@angular/core';
import { ApiService } from '../../core/api.service';
import { Questionario, RespostaItem } from '../../core/models';
import { NotificacaoService } from '../../core/notificacao.service';

type Escolha = { mais?: number; menos?: number };

/**
 * Página pública (sem login) onde o colaborador responde o DISC pelo link recebido.
 * Um grupo por vez, pensado para celular. O progresso fica salvo no navegador.
 */
@Component({
  selector: 'app-questionario',
  styles: `
    .opcao { display: grid; grid-template-columns: 1fr auto auto; gap: .5rem; align-items: center; padding: .6rem .75rem; border: 1px solid var(--bs-border-color); border-radius: .5rem; }
    .opcao + .opcao { margin-top: .5rem; }
    .opcao .btn { min-width: 4.5rem; }
  `,
  template: `
    <main class="min-vh-100 py-4 px-3" style="background: #eef2f7">
      <div class="mx-auto" style="max-width: 560px">
        <div class="text-center mb-3">
          <div class="d-inline-flex gap-1 mb-1">
            <span class="badge-perfil fator-D">D</span><span class="badge-perfil fator-I">I</span>
            <span class="badge-perfil fator-S">S</span><span class="badge-perfil fator-C">C</span>
          </div>
          <div class="small text-body-secondary">Avaliação de perfil comportamental</div>
        </div>

        @if (erro()) {
          <div class="card"><div class="card-body text-center py-5">
            <i class="bi bi-info-circle fs-1 text-primary"></i>
            <p class="mt-3 mb-0">{{ erro() }}</p>
          </div></div>
        } @else if (concluido()) {
          <div class="card"><div class="card-body text-center py-5">
            <i class="bi bi-check-circle-fill fs-1 text-success"></i>
            <h1 class="h4 mt-3">Obrigado, {{ dados()?.nomeColaborador }}!</h1>
            <p class="text-body-secondary mb-0">Suas respostas foram enviadas ao RH. Você já pode fechar esta página.</p>
          </div></div>
        } @else if (dados(); as q) {
          @if (!iniciado()) {
            <div class="card"><div class="card-body p-4">
              <h1 class="h4">Olá, {{ q.nomeColaborador }}!</h1>
              <p>A <strong>{{ q.empresaNome }}</strong> convidou você a responder uma avaliação de perfil comportamental (DISC).</p>
              <ul class="small">
                <li>São <strong>{{ q.questoes.length }} grupos</strong> de 4 palavras. Leva cerca de 10 minutos.</li>
                <li>Em cada grupo, marque a palavra que <strong class="text-success">MAIS</strong> combina com você e a que <strong class="text-danger">MENOS</strong> combina.</li>
                <li>Não existe resposta certa ou errada. Responda pensando em como você age no trabalho.</li>
                <li>Seu progresso fica salvo neste aparelho caso a página seja fechada.</li>
              </ul>
              <div class="termo border rounded p-3 small bg-body-tertiary mb-3">
                <div class="fw-semibold mb-2"><i class="bi bi-shield-lock me-1"></i>Termo de consentimento (LGPD)</div>
                <p class="mb-2">Ao participar, você autoriza a <strong>{{ q.empresaNome }}</strong> a tratar suas respostas para gerar um perfil comportamental, com estas condições:</p>
                <ul class="mb-0 ps-3">
                  <li><strong>Finalidade:</strong> apoiar o RH em desenvolvimento, formação de equipes e seleção. O resultado é um apoio à decisão e não é usado sozinho para contratar ou desligar ninguém.</li>
                  <li><strong>Acesso:</strong> somente a equipe de RH da empresa.</li>
                  <li><strong>Guarda:</strong>
                    @if (q.mesesRetencao > 0) {
                      enquanto houver vínculo ou processo seletivo e por até {{ q.mesesRetencao }} meses depois. Em seguida, seus dados pessoais são anonimizados.
                    } @else {
                      enquanto houver vínculo ou processo seletivo. Depois, seus dados pessoais são anonimizados.
                    }
                  </li>
                  <li><strong>Seus direitos:</strong> você pode pedir ao RH, a qualquer momento, acesso ao seu resultado, correção ou exclusão dos seus dados.</li>
                  <li>A participação é voluntária.</li>
                </ul>
              </div>
              <div class="form-check mb-3">
                <input class="form-check-input" type="checkbox" id="aceite" [checked]="aceite()" (change)="aceitar($any($event.target).checked)" />
                <label class="form-check-label" for="aceite">Li e aceito o termo de consentimento.</label>
              </div>
              <button class="btn btn-primary w-100 btn-lg" [disabled]="!aceite()" (click)="iniciado.set(true)">{{ respondidas() > 0 ? 'Continuar' : 'Começar' }}</button>
            </div></div>
          } @else {
            @let questao = q.questoes[indice()];
            <div class="d-flex justify-content-between small text-body-secondary mb-1">
              <span>Grupo {{ indice() + 1 }} de {{ q.questoes.length }}</span>
              <span>{{ respondidas() }} respondido(s)</span>
            </div>
            <div class="progress mb-3" style="height: 6px">
              <div class="progress-bar" [style.width.%]="(respondidas() / q.questoes.length) * 100"></div>
            </div>

            <div class="card">
              <div class="card-body">
                <p class="small text-body-secondary mb-3">Qual palavra <strong class="text-success">MAIS</strong> e qual <strong class="text-danger">MENOS</strong> descreve você?</p>
                @for (alt of questao.alternativas; track alt.id) {
                  <div class="opcao" [class.border-success]="escolha(questao.id).mais === alt.id" [class.border-danger]="escolha(questao.id).menos === alt.id">
                    <span class="fw-semibold">{{ alt.texto }}</span>
                    <button type="button" class="btn btn-sm" [class]="escolha(questao.id).mais === alt.id ? 'btn-success' : 'btn-outline-success'" (click)="marcar(questao.id, 'mais', alt.id)">Mais</button>
                    <button type="button" class="btn btn-sm" [class]="escolha(questao.id).menos === alt.id ? 'btn-danger' : 'btn-outline-danger'" (click)="marcar(questao.id, 'menos', alt.id)">Menos</button>
                  </div>
                }
              </div>
            </div>

            <div class="d-flex justify-content-between mt-3 gap-2">
              <button class="btn btn-outline-secondary" [disabled]="indice() === 0" (click)="indice.set(indice() - 1)"><i class="bi bi-chevron-left"></i> Anterior</button>
              @if (indice() < q.questoes.length - 1) {
                <button class="btn btn-primary" [disabled]="!completo(questao.id)" (click)="indice.set(indice() + 1)">Próximo <i class="bi bi-chevron-right"></i></button>
              } @else {
                <button class="btn btn-success" [disabled]="respondidas() < q.questoes.length || enviando()" (click)="enviar()">
                  @if (enviando()) { <span class="spinner-border spinner-border-sm me-1"></span> }
                  Enviar respostas
                </button>
              }
            </div>
          }
        }
      </div>
    </main>
  `,
})
export class QuestionarioPage {
  private api = inject(ApiService);
  private notificacao = inject(NotificacaoService);
  readonly token = input.required<string>();

  protected dados = signal<Questionario | null>(null);
  protected erro = signal('');
  protected iniciado = signal(false);
  protected concluido = signal(false);
  protected enviando = signal(false);
  protected indice = signal(0);
  protected aceite = signal(false);
  protected escolhas = signal<Record<number, Escolha>>({});
  protected respondidas = computed(() => Object.keys(this.escolhas()).filter((id) => this.completo(+id)).length);

  private get chave() {
    return `disc.respostas.${this.token()}`;
  }

  private get chaveAceite() {
    return `${this.chave}.aceite`;
  }

  ngOnInit() {
    try {
      this.escolhas.set(JSON.parse(localStorage.getItem(this.chave) ?? '{}'));
    } catch { /* progresso inválido: começa do zero */ }
    this.aceite.set(localStorage.getItem(this.chaveAceite) === '1');

    this.api.questionario(this.token()).subscribe({
      next: (q) => {
        this.dados.set(q);
        const primeiroPendente = q.questoes.findIndex((x) => !this.completo(x.id));
        this.indice.set(primeiroPendente === -1 ? q.questoes.length - 1 : primeiroPendente);
      },
      error: (e) => this.erro.set(NotificacaoService.mensagem(e)),
    });
  }

  protected escolha(questaoId: number): Escolha {
    return this.escolhas()[questaoId] ?? {};
  }

  protected completo(questaoId: number): boolean {
    const e = this.escolhas()[questaoId];
    return !!e?.mais && !!e?.menos;
  }

  marcar(questaoId: number, tipo: 'mais' | 'menos', alternativaId: number) {
    const atual = { ...this.escolha(questaoId) };
    const outro = tipo === 'mais' ? 'menos' : 'mais';
    atual[tipo] = alternativaId;
    if (atual[outro] === alternativaId) delete atual[outro]; // a mesma palavra não pode ser MAIS e MENOS
    this.escolhas.update((todas) => ({ ...todas, [questaoId]: atual }));
    localStorage.setItem(this.chave, JSON.stringify(this.escolhas()));

    // Avança sozinho quando o grupo fica completo
    const total = this.dados()?.questoes.length ?? 0;
    if (this.completo(questaoId) && this.indice() < total - 1) setTimeout(() => this.indice.update((i) => i + 1), 250);
  }

  aceitar(aceito: boolean) {
    this.aceite.set(aceito);
    if (aceito) localStorage.setItem(this.chaveAceite, '1');
    else localStorage.removeItem(this.chaveAceite);
  }

  enviar() {
    const respostas: RespostaItem[] = Object.entries(this.escolhas()).map(([id, e]) => ({
      questaoId: +id, maisAlternativaId: e.mais!, menosAlternativaId: e.menos!,
    }));
    this.enviando.set(true);
    this.api.responder(this.token(), respostas, this.aceite()).subscribe({
      next: () => {
        localStorage.removeItem(this.chave);
        localStorage.removeItem(this.chaveAceite);
        this.concluido.set(true);
      },
      error: (e) => {
        this.notificacao.erro(e);
        this.enviando.set(false);
      },
    });
  }
}
