import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  AderenciaCargo, Avaliacao, AvaliacaoDetalhe, Cargo, CargoRequest, Ranking, Colaborador, ColaboradorRequest, Dashboard, Departamento, Empresa,
  Filtro, Paged, Perfil, Questionario, RespostaItem, Usuario, UsuarioRequest,
} from './models';

/** Acesso centralizado à API REST do backend. */
@Injectable({ providedIn: 'root' })
export class ApiService {
  private http = inject(HttpClient);

  private params(filtro: Filtro = {}): HttpParams {
    let params = new HttpParams();
    for (const [chave, valor] of Object.entries(filtro)) {
      if (valor !== null && valor !== undefined && valor !== '') params = params.set(chave, String(valor));
    }
    return params;
  }

  private status(recurso: string, id: string, ativo: boolean) {
    return this.http.patch<void>(`/api/${recurso}/${id}/status`, { ativo });
  }

  // Dashboard
  dashboard = () => this.http.get<Dashboard>('/api/dashboard');

  // Usuários
  usuarios = (f: Filtro) => this.http.get<Paged<Usuario>>('/api/usuarios', { params: this.params(f) });
  criarUsuario = (r: UsuarioRequest) => this.http.post<Usuario>('/api/usuarios', r);
  atualizarUsuario = (id: string, r: UsuarioRequest) => this.http.put<Usuario>(`/api/usuarios/${id}`, r);
  statusUsuario = (id: string, ativo: boolean) => this.status('usuarios', id, ativo);
  alterarSenha = (senhaAtual: string, novaSenha: string) => this.http.post<void>('/api/auth/alterar-senha', { senhaAtual, novaSenha });

  recuperarSenha = (loginOuEmail: string) => this.http.post<void>('/api/auth/recuperar-senha', { loginOuEmail });
  redefinirSenha = (token: string, novaSenha: string) => this.http.post<void>('/api/auth/redefinir-senha', { token, novaSenha });

  // Perfis
  perfis = () => this.http.get<Perfil[]>('/api/perfis');
  criarPerfil = (r: Partial<Perfil>) => this.http.post<Perfil>('/api/perfis', r);
  atualizarPerfil = (id: string, r: Partial<Perfil>) => this.http.put<Perfil>(`/api/perfis/${id}`, r);
  statusPerfil = (id: string, ativo: boolean) => this.status('perfis', id, ativo);

  // Empresas
  empresas = (f: Filtro = {}) => this.http.get<Empresa[]>('/api/empresas', { params: this.params(f) });
  criarEmpresa = (r: Partial<Empresa>) => this.http.post<Empresa>('/api/empresas', r);
  atualizarEmpresa = (id: string, r: Partial<Empresa>) => this.http.put<Empresa>(`/api/empresas/${id}`, r);
  statusEmpresa = (id: string, ativo: boolean) => this.status('empresas', id, ativo);

  // Departamentos
  departamentos = (f: Filtro = {}) => this.http.get<Departamento[]>('/api/departamentos', { params: this.params(f) });
  criarDepartamento = (r: Partial<Departamento>) => this.http.post<Departamento>('/api/departamentos', r);
  atualizarDepartamento = (id: string, r: Partial<Departamento>) => this.http.put<Departamento>(`/api/departamentos/${id}`, r);
  statusDepartamento = (id: string, ativo: boolean) => this.status('departamentos', id, ativo);

  // Colaboradores
  colaboradores = (f: Filtro) => this.http.get<Paged<Colaborador>>('/api/colaboradores', { params: this.params(f) });
  colaborador = (id: string) => this.http.get<Colaborador>(`/api/colaboradores/${id}`);
  criarColaborador = (r: ColaboradorRequest) => this.http.post<Colaborador>('/api/colaboradores', r);
  atualizarColaborador = (id: string, r: ColaboradorRequest) => this.http.put<Colaborador>(`/api/colaboradores/${id}`, r);
  statusColaborador = (id: string, ativo: boolean) => this.status('colaboradores', id, ativo);
  anonimizarColaborador = (id: string) => this.http.post<void>(`/api/colaboradores/${id}/anonimizar`, {});

  // Cargos (perfil ideal)
  cargos = (f: Filtro = {}) => this.http.get<Cargo[]>('/api/cargos', { params: this.params(f) });
  criarCargo = (r: CargoRequest) => this.http.post<Cargo>('/api/cargos', r);
  atualizarCargo = (id: string, r: CargoRequest) => this.http.put<Cargo>(`/api/cargos/${id}`, r);
  statusCargo = (id: string, ativo: boolean) => this.status('cargos', id, ativo);
  rankingCargo = (id: string, f: Filtro = {}) => this.http.get<Ranking>(`/api/cargos/${id}/ranking`, { params: this.params(f) });

  // Avaliações
  avaliacoes = (f: Filtro) => this.http.get<Paged<Avaliacao>>('/api/avaliacoes', { params: this.params(f) });
  avaliacao = (id: string) => this.http.get<AvaliacaoDetalhe>(`/api/avaliacoes/${id}`);
  criarAvaliacao = (colaboradorId: string, diasValidade?: number, enviarEmail = false) =>
    this.http.post<Avaliacao>('/api/avaliacoes', { colaboradorId, diasValidade, enviarEmail });
  enviarConvite = (id: string) => this.http.post<Avaliacao>(`/api/avaliacoes/${id}/enviar-convite`, {});
  aderenciaAvaliacao = (id: string) => this.http.get<AderenciaCargo[]>(`/api/avaliacoes/${id}/aderencia`);
  cancelarAvaliacao = (id: string) => this.http.post<void>(`/api/avaliacoes/${id}/cancelar`, {});

  // Questionário público
  questionario = (token: string): Observable<Questionario> => this.http.get<Questionario>(`/api/questionario/${token}`);
  responder = (token: string, respostas: RespostaItem[], consentimento: boolean) =>
    this.http.post<void>(`/api/questionario/${token}`, { respostas, consentimento });
}
