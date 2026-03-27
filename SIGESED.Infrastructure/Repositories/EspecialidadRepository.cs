using Microsoft.EntityFrameworkCore;
using SIGESED.Core.Entities;
using SIGESED.Core.Interfaces;
using SIGESED.Infrastructure.Data;

namespace SIGESED.Infrastructure.Repositories
{
    public class EspecialidadRepository : IEspecialidadRepository
    {
        private readonly SigesedDbContext _context;

        public EspecialidadRepository(SigesedDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<especialidad>> GetAllAsync()
        {
            return await _context.especialidades.ToListAsync();
        }

        public async Task<especialidad?> GetByIdAsync(int id)
        {
            return await _context.especialidades.FindAsync(id);
        }

        public async Task<especialidad> AddAsync(especialidad especialidad)
        {
            _context.especialidades.Add(especialidad);
            await _context.SaveChangesAsync();
            return especialidad;
        }

        public async Task UpdateAsync(especialidad especialidad)
        {
            _context.especialidades.Update(especialidad);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var especialidad = await _context.especialidades.FindAsync(id);

            if (especialidad != null)
            {
                _context.especialidades.Remove(especialidad);
                await _context.SaveChangesAsync();
            }
        }
    }
}