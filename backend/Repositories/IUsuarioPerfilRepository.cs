using backend.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Repositories
{
    public interface IUsuarioPerfilRepository
    {
        Task<IEnumerable<UsuarioPerfil>> GetAllAsync();
        Task<UsuarioPerfil?> GetByIdAsync(Guid id);
        Task<UsuarioPerfil?> GetByUsuarioPerfilAsync(Guid usuarioId, Guid perfilId);
        Task AddAsync(UsuarioPerfil usuarioPerfil);
        Task UpdateAsync(UsuarioPerfil usuarioPerfil);
    }
}