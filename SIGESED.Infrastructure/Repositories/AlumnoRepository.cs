using Microsoft.EntityFrameworkCore;
using SIGESED.Core.Entities;
using SIGESED.Core.Interfaces;
using SIGESED.Infrastructure.Data;

namespace SIGESED.Infrastructure.Repositories
{
    public class AlumnoRepository : IAlumnoRepository
    {
        private readonly SigesedDbContext _context;

        public AlumnoRepository(SigesedDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<alumno>> GetAllAsync()
        {
            return await _context.alumnos
                .Include(a => a.plantel)
                .Include(a => a.grupo)
                .ToListAsync();
        }

        public async Task<alumno?> GetByIdAsync(string id)
        {
            return await _context.alumnos
                .Include(a => a.plantel)
                .Include(a => a.grupo)
                .FirstOrDefaultAsync(a => a.id == id);
        }

        public async Task<alumno> AddAsync(alumno alumno)
        {
            _context.alumnos.Add(alumno);
            await _context.SaveChangesAsync();
            return alumno;
        }

        public async Task UpdateAsync(alumno alumno)
        {
            _context.alumnos.Update(alumno);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var alumno = await _context.alumnos.FindAsync(id);

            if (alumno != null)
            {
                _context.alumnos.Remove(alumno);
                await _context.SaveChangesAsync();
            }
        }
    }
}