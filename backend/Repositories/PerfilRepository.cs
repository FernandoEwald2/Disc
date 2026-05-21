using backend.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Repositories
{
    public class PerfilRepository : IPerfilRepository
    {
        private readonly AppDbContext _context;
        public PerfilRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Perfil>> GetAllAsync()
        {
            return await _context.Set<Perfil>().ToListAsync();
        }

        public async Task<Perfil?> GetByIdAsync(Guid id)
        {
            return await _context.Set<Perfil>().FindAsync(id);
        }

        public async Task<Perfil?> GetByNomeAsync(string nome)
        {
            return await _context.Set<Perfil>().FirstOrDefaultAsync(p => p.Nome == nome);
        }

        public async Task AddAsync(Perfil perfil)
        {
            await _context.Set<Perfil>().AddAsync(perfil);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Perfil perfil)
        {
            _context.Set<Perfil>().Update(perfil);
            await _context.SaveChangesAsync();
        }
    }
}