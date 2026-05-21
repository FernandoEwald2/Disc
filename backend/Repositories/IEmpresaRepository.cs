using backend.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Repositories
{
    public interface IEmpresaRepository
    {
        Task<IEnumerable<Empresa>> GetAllAsync();
        Task<Empresa?> GetByIdAsync(Guid id);
        Task AddAsync(Empresa empresa);
        Task UpdateAsync(Empresa empresa);
        Task InativarAsync(Guid id);
    }
}