using backend.Models.Requests;
using backend.Models.Responses;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services
{
    public interface IDepartamentoService
    {
        Task<IEnumerable<DepartamentoResponse>> GetAllAsync();
        Task<DepartamentoResponse?> GetByIdAsync(Guid id);
        Task<DepartamentoResponse> CreateAsync(DepartamentoCreateRequest request);
        Task<DepartamentoResponse?> UpdateAsync(Guid id, DepartamentoUpdateRequest request);
        Task<bool> InativarAsync(Guid id);
    }
}