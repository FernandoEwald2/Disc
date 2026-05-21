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
    public class EmpresaService : IEmpresaService
    {
        private readonly IEmpresaRepository _repository;
        private readonly IMapper _mapper;
        public EmpresaService(IEmpresaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EmpresaResponse>> GetAllAsync()
        {
            var empresas = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<EmpresaResponse>>(empresas);
        }

        public async Task<EmpresaResponse?> GetByIdAsync(Guid id)
        {
            var empresa = await _repository.GetByIdAsync(id);
            return empresa == null ? null : _mapper.Map<EmpresaResponse>(empresa);
        }

        public async Task<EmpresaResponse> CreateAsync(EmpresaCreateRequest request)
        {
            var empresa = _mapper.Map<Empresa>(request);
            empresa.Id = Guid.NewGuid();
            empresa.Ativo = true;
            await _repository.AddAsync(empresa);
            return _mapper.Map<EmpresaResponse>(empresa);
        }

        public async Task<EmpresaResponse?> UpdateAsync(Guid id, EmpresaUpdateRequest request)
        {
            var empresa = await _repository.GetByIdAsync(id);
            if (empresa == null) return null;
            _mapper.Map(request, empresa);
            await _repository.UpdateAsync(empresa);
            return _mapper.Map<EmpresaResponse>(empresa);
        }

        public async Task<bool> InativarAsync(Guid id)
        {
            var empresa = await _repository.GetByIdAsync(id);
            if (empresa == null) return false;
            await _repository.InativarAsync(id);
            return true;
        }
    }
}