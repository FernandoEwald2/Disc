using AutoMapper;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;
using backend.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services
{
    public class UsuarioPerfilService : IUsuarioPerfilService
    {
        private readonly IUsuarioPerfilRepository _repository;
        private readonly IMapper _mapper;
        public UsuarioPerfilService(IUsuarioPerfilRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UsuarioPerfilResponse>> GetAllAsync()
        {
            var vinculos = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<UsuarioPerfilResponse>>(vinculos);
        }

        public async Task<UsuarioPerfilResponse?> GetByIdAsync(Guid id)
        {
            var vinculo = await _repository.GetByIdAsync(id);
            return vinculo == null ? null : _mapper.Map<UsuarioPerfilResponse>(vinculo);
        }

        public async Task<UsuarioPerfilResponse?> CreateAsync(UsuarioPerfilCreateRequest request)
        {
            // Validar unicidade
            var existente = await _repository.GetByUsuarioPerfilAsync(request.UsuarioId, request.PerfilId);
            if (existente != null) return null;
            var vinculo = _mapper.Map<UsuarioPerfil>(request);
            vinculo.Id = Guid.NewGuid();
            vinculo.CriadoEm = DateTime.UtcNow;
            await _repository.AddAsync(vinculo);
            return _mapper.Map<UsuarioPerfilResponse>(vinculo);
        }

        public async Task<bool> InativarAsync(Guid id)
        {
            var vinculo = await _repository.GetByIdAsync(id);
            if (vinculo == null) return false;
            // Não remove, apenas lógica de inativação se necessário (adapte conforme regra)
            // Exemplo: adicionar campo Ativo futuramente
            return true;
        }
    }
}