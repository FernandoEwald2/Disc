using backend.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Repositories
{
    public interface IPerfilRepository
    {
        Task<IEnumerable<Perfil>> GetAllAsync();
        Task<Perfil?> GetByIdAsync(Guid id);
        Task<Perfil?> GetByNomeAsync(string nome);
        Task AddAsync(Perfil perfil);
        Task UpdateAsync(Perfil perfil);
    }
}