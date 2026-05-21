using backend.Models.Requests;
using backend.Models.Responses;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services
{
    public interface IEmpresaService
    {
        Task<IEnumerable<EmpresaResponse>> GetAllAsync();
        Task<EmpresaResponse?> GetByIdAsync(Guid id);
        Task<EmpresaResponse> CreateAsync(EmpresaCreateRequest request);
        Task<EmpresaResponse?> UpdateAsync(Guid id, EmpresaUpdateRequest request);
        Task<bool> InativarAsync(Guid id);
    }
}