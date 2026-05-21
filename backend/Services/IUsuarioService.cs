using backend.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using backend.Models.Requests;
using backend.Models.Responses;

namespace backend.Services
{
    public interface IUsuarioService
    {
        Task<UsuarioResponse?> GetByIdAsync(Guid id);
        Task<UsuarioResponse?> GetByEmailAsync(string email);
        Task<IEnumerable<UsuarioResponse>> GetAllAsync();
        Task<UsuarioResponse?> CreateAsync(UsuarioCreateRequest request);
        Task<UsuarioResponse?> UpdateAsync(Guid id, UsuarioUpdateRequest request);
        Task DeleteAsync(Guid id);
    }
}
