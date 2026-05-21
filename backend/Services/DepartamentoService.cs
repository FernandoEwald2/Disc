using AutoMapper;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;
using backend.Repositories;

namespace backend.Services
{
    public class DepartamentoService : IDepartamentoService
    {
        private readonly IDepartamentoRepository _repository;
        private readonly IMapper _mapper;
        public DepartamentoService(IDepartamentoRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DepartamentoResponse>> GetAllAsync()
        {
            var departamentos = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<DepartamentoResponse>>(departamentos);
        }

        public async Task<DepartamentoResponse?> GetByIdAsync(Guid id)
        {
            Departamento? departamento = await _repository.GetByIdAsync(id);
            return departamento == null ? null : _mapper.Map<DepartamentoResponse>(departamento);
        }

        public async Task<DepartamentoResponse> CreateAsync(DepartamentoCreateRequest request)
        {
            var departamento = _mapper.Map<Departamento>(request);
            departamento.Id = Guid.NewGuid();
            departamento.Ativo = true;
            departamento.CriadoEm = DateTime.UtcNow;
            await _repository.AddAsync(departamento);
            return _mapper.Map<DepartamentoResponse>(departamento);
        }

        public async Task<DepartamentoResponse?> UpdateAsync(Guid id, DepartamentoUpdateRequest request)
        {
            var departamento = await _repository.GetByIdAsync(id);
            if (departamento == null) return null;
            _mapper.Map(request, departamento);
            await _repository.UpdateAsync(departamento);
            return _mapper.Map<DepartamentoResponse>(departamento);
        }

        public async Task<bool> InativarAsync(Guid id)
        {
            var departamento = await _repository.GetByIdAsync(id);
            if (departamento == null) return false;
            await _repository.InativarAsync(id);
            return true;
        }
    }
}