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
    public class PerfilService : IPerfilService
    {
        private readonly IPerfilRepository _repository;
        private readonly IMapper _mapper;
        public PerfilService(IPerfilRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PerfilResponse>> GetAllAsync()
        {
            var perfis = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<PerfilResponse>>(perfis);
        }

        public async Task<PerfilResponse?> GetByIdAsync(Guid id)
        {
            var perfil = await _repository.GetByIdAsync(id);
            return perfil == null ? null : _mapper.Map<PerfilResponse>(perfil);
        }

        public async Task<PerfilResponse?> CreateAsync(PerfilCreateRequest request)
        {
            // Validar unicidade do nome
            var existente = await _repository.GetByNomeAsync(request.Nome);
            if (existente != null) return null;
            var perfil = _mapper.Map<Perfil>(request);
            perfil.Id = Guid.NewGuid();
            perfil.Ativo = true;
            perfil.CriadoEm = DateTime.UtcNow;
            await _repository.AddAsync(perfil);
            return _mapper.Map<PerfilResponse>(perfil);
        }

        public async Task<PerfilResponse?> UpdateAsync(Guid id, PerfilUpdateRequest request)
        {
            var perfil = await _repository.GetByIdAsync(id);
            if (perfil == null) return null;
            // Validar unicidade do nome se alterado
            if (perfil.Nome != request.Nome)
            {
                var existente = await _repository.GetByNomeAsync(request.Nome);
                if (existente != null) return null;
            }
            _mapper.Map(request, perfil);
            await _repository.UpdateAsync(perfil);
            return _mapper.Map<PerfilResponse>(perfil);
        }

        public async Task<bool> InativarAsync(Guid id)
        {
            var perfil = await _repository.GetByIdAsync(id);
            if (perfil == null) return false;
            perfil.Ativo = false;
            await _repository.UpdateAsync(perfil);
            return true;
        }
    }
}