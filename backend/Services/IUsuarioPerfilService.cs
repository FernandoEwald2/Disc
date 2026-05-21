using backend.Models.Requests;
using backend.Models.Responses;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services
{
    public interface IUsuarioPerfilService
    {
        Task<IEnumerable<UsuarioPerfilResponse>> GetAllAsync();
        Task<UsuarioPerfilResponse?> GetByIdAsync(Guid id);
        Task<UsuarioPerfilResponse?> CreateAsync(UsuarioPerfilCreateRequest request);
        Task<bool> InativarAsync(Guid id);
    }
}