export interface Paged<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
}

export interface Filtro {
  page?: number;
  pageSize?: number;
  busca?: string;
  ativo?: boolean | string | null;
  [chave: string]: string | number | boolean | null | undefined;
}

export interface LoginResponse {
  token: string;
  expiraEm: string;
  nome: string;
  login: string;
  perfis: string[];
}

export interface Usuario {
  id: string;
  nome: string;
  login: string;
  email: string;
  ativo: boolean;
  criadoEm: string;
  perfilIds: string[];
  perfis: string[];
}

export interface UsuarioRequest {
  nome: string;
  login: string;
  email: string;
  senha?: string | null;
  perfilIds: string[];
}

export interface Perfil {
  id: string;
  nome: string;
  descricao?: string | null;
  ativo: boolean;
  criadoEm: string;
  sistema: boolean;
}

export interface Empresa {
  id: string;
  nome: string;
  cnpj?: string | null;
  ativo: boolean;
  criadoEm: string;
  totalDepartamentos: number;
  totalColaboradores: number;
}

export interface Departamento {
  id: string;
  empresaId: string;
  empresaNome: string;
  nome: string;
  ativo: boolean;
  criadoEm: string;
}

export type TipoColaborador = 'Colaborador' | 'Candidato';

export interface Colaborador {
  id: string;
  empresaId: string;
  empresaNome: string;
  departamentoId?: string | null;
  departamentoNome?: string | null;
  nome: string;
  email: string;
  cpfMascarado?: string | null;
  telefone?: string | null;
  cargo?: string | null;
  tipo: TipoColaborador;
  ativo: boolean;
  criadoEm: string;
  ultimoPerfil?: string | null;
  ultimaAvaliacaoEm?: string | null;
  anonimizadoEm?: string | null;
}

export interface ColaboradorRequest {
  empresaId: string | null;
  departamentoId: string | null;
  nome: string;
  email: string;
  cpf: string | null;
  telefone: string | null;
  cargo: string | null;
  tipo: TipoColaborador;
}

export type StatusAvaliacao = 'Pendente' | 'Concluida' | 'Cancelada' | 'Expirada';

export interface Avaliacao {
  id: string;
  colaboradorId: string;
  colaboradorNome: string;
  colaboradorEmail: string;
  empresaNome: string;
  departamentoNome?: string | null;
  cargo?: string | null;
  status: StatusAvaliacao;
  token: string;
  criadoEm: string;
  expiraEm: string;
  concluidaEm?: string | null;
  perfil?: string | null;
  consentimentoEm?: string | null;
  conviteEnviadoEm?: string | null;
  lembreteEnviadoEm?: string | null;
}

export interface FatorResultado {
  fator: string;
  nome: string;
  pontos: number;
  percentual: number;
}

export interface ResultadoDisc {
  perfil: string;
  titulo: string;
  resumo: string;
  fatores: FatorResultado[];
  pontosFortes: string[];
  pontosAtencao: string[];
  comoComunicar: string[];
  motivadores: string[];
  ambienteIdeal: string;
}

export interface AvaliacaoDetalhe {
  avaliacao: Avaliacao;
  resultado?: ResultadoDisc | null;
}

export interface Questionario {
  nomeColaborador: string;
  empresaNome: string;
  expiraEm: string;
  mesesRetencao: number;
  questoes: { id: number; ordem: number; alternativas: { id: number; texto: string }[] }[];
}

export interface RespostaItem {
  questaoId: number;
  maisAlternativaId: number;
  menosAlternativaId: number;
}

export interface Dashboard {
  colaboradores: number;
  empresas: number;
  avaliacoesPendentes: number;
  avaliacoesConcluidas: number;
  concluidasUltimos30Dias: number;
  distribuicaoPerfis: { fator: string; nome: string; total: number }[];
  porDepartamento: { departamentoId?: string | null; departamento: string; empresa: string; avaliados: number; d: number; i: number; s: number; c: number; equilibrado: number }[];
  ultimasConcluidas: Avaliacao[];
}

export interface Percentuais {
  d: number;
  i: number;
  s: number;
  c: number;
}

export interface Cargo {
  id: string;
  empresaId?: string | null;
  empresaNome?: string | null;
  nome: string;
  descricao?: string | null;
  idealD: number;
  idealI: number;
  idealS: number;
  idealC: number;
  perfilIdeal: string;
  ativo: boolean;
  criadoEm: string;
}

export interface CargoRequest {
  empresaId: string | null;
  nome: string;
  descricao: string | null;
  idealD: number;
  idealI: number;
  idealS: number;
  idealC: number;
}

export interface RankingItem {
  colaboradorId: string;
  nome: string;
  tipo: TipoColaborador;
  empresaNome: string;
  departamentoNome?: string | null;
  avaliacaoId: string;
  perfil: string;
  concluidaEm: string;
  aderencia: number;
  percentuais: Percentuais;
}

export interface Ranking {
  cargo: Cargo;
  itens: RankingItem[];
}

export interface AderenciaCargo {
  cargoId: string;
  nome: string;
  empresaNome?: string | null;
  perfilIdeal: string;
  aderencia: number;
  ideal: Percentuais;
}

export const NOMES_FATORES: Record<string, string> = {
  D: 'Dominância',
  I: 'Influência',
  S: 'Estabilidade',
  C: 'Conformidade',
};

/** Perfil de quem empatou nos quatro fatores. */
export const PERFIL_EQUILIBRADO = 'EQ';
