using Microsoft.EntityFrameworkCore;
using SIGESED.Core.Entities;
using SIGESED.Core.Interfaces;
using SIGESED.Infrastructure.Data;

namespace SIGESED.Infrastructure.Repositories
{
    public class CicloEscolarRepository : ICicloEscolarRepository
    {
        private readonly SigesedDbContext _context;

        public CicloEscolarRepository(SigesedDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ciclo_escolar>> GetAllAsync()
        {
            return await _context.ciclos_escolares.ToListAsync();
        }

        public async Task<ciclo_escolar?> GetByIdAsync(string id)
        {
            return await _context.ciclos_escolares
                .FirstOrDefaultAsync(c => c.id == id);
        }

        public async Task<ciclo_escolar> AddAsync(ciclo_escolar ciclo)
        {
            _context.ciclos_escolares.Add(ciclo);
            await _context.SaveChangesAsync();
            return ciclo;
        }

        public async Task UpdateAsync(ciclo_escolar ciclo)
        {
            _context.ciclos_escolares.Update(ciclo);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var ciclo = await _context.ciclos_escolares.FindAsync(id);

            if (ciclo != null)
            {
                _context.ciclos_escolares.Remove(ciclo);
                await _context.SaveChangesAsync();
            }
        }
    }
}