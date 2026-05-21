using backend.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Repositories
{
    public class UsuarioPerfilRepository : IUsuarioPerfilRepository
    {
        private readonly AppDbContext _context;
        public UsuarioPerfilRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UsuarioPerfil>> GetAllAsync()
        {
            return await _context.Set<UsuarioPerfil>().ToListAsync();
        }

        public async Task<UsuarioPerfil?> GetByIdAsync(Guid id)
        {
            return await _context.Set<UsuarioPerfil>().FindAsync(id);
        }

        public async Task<UsuarioPerfil?> GetByUsuarioPerfilAsync(Guid usuarioId, Guid perfilId)
        {
            return await _context.Set<UsuarioPerfil>().FirstOrDefaultAsync(up => up.UsuarioId == usuarioId && up.PerfilId == perfilId);
        }

        public async Task AddAsync(UsuarioPerfil usuarioPerfil)
        {
            await _context.Set<UsuarioPerfil>().AddAsync(usuarioPerfil);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(UsuarioPerfil usuarioPerfil)
        {
            _context.Set<UsuarioPerfil>().Update(usuarioPerfil);
            await _context.SaveChangesAsync();
        }
    }
}