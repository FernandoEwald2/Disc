using backend.Models.Requests;
using backend.Models.Responses;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services
{
    public interface IPerfilService
    {
        Task<IEnumerable<PerfilResponse>> GetAllAsync();
        Task<PerfilResponse?> GetByIdAsync(Guid id);
        Task<PerfilResponse?> CreateAsync(PerfilCreateRequest request);
        Task<PerfilResponse?> UpdateAsync(Guid id, PerfilUpdateRequest request);
        Task<bool> InativarAsync(Guid id);
    }
}