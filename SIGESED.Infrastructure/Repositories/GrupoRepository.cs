using Microsoft.EntityFrameworkCore;
using SIGESED.Core.Entities;
using SIGESED.Core.Interfaces;
using SIGESED.Infrastructure.Data;

namespace SIGESED.Infrastructure.Repositories
{
    public class GrupoRepository : IGrupoRepository
    {
        private readonly SigesedDbContext _context;

        public GrupoRepository(SigesedDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<grupo>> GetAllAsync()
        {
            return await _context.grupos
                .Include(g => g.plantel)
                .Include(g => g.especialidad)
                .ToListAsync();
        }

        public async Task<grupo?> GetByIdAsync(int id)
        {
            return await _context.grupos
                .Include(g => g.plantel)
                .Include(g => g.especialidad)
                .FirstOrDefaultAsync(g => g.id == id);
        }

        public async Task<grupo> AddAsync(grupo grupo)
        {
            _context.grupos.Add(grupo);
            await _context.SaveChangesAsync();
            return grupo;
        }

        public async Task UpdateAsync(grupo grupo)
        {
            _context.grupos.Update(grupo);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var grupo = await _context.grupos.FindAsync(id);

            if (grupo != null)
            {
                _context.grupos.Remove(grupo);
                await _context.SaveChangesAsync();
            }
        }
    }
}