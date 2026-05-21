using backend.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Repositories
{
    public interface IDepartamentoRepository
    {
        Task<IEnumerable<Departamento>> GetAllAsync();
        Task<Departamento?> GetByIdAsync(Guid id);
        Task AddAsync(Departamento departamento);
        Task UpdateAsync(Departamento departamento);
        Task InativarAsync(Guid id);
    }
}