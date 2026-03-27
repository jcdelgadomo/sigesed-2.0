using Microsoft.EntityFrameworkCore;
using SIGESED.Core.Entities;
using SIGESED.Core.Interfaces;
using SIGESED.Infrastructure.Data;

namespace SIGESED.Infrastructure.Repositories
{
    public class PlantelRepository : IPlantelRepository
    {
        private readonly SigesedDbContext _context;

        public PlantelRepository(SigesedDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<plantel>> GetAllAsync()
        {
            return await _context.plantel.ToListAsync();
        }

        public async Task<plantel?> GetByIdAsync(int id)
        {
            return await _context.plantel.FindAsync(id);
        }

        public async Task<plantel> AddAsync(plantel plantel)
        {
            _context.plantel.Add(plantel);
            await _context.SaveChangesAsync();
            return plantel;
        }

        public async Task UpdateAsync(plantel plantel)
        {
            _context.plantel.Update(plantel);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var plantel = await _context.plantel.FindAsync(id);

            if (plantel != null)
            {
                _context.plantel.Remove(plantel);
                await _context.SaveChangesAsync();
            }
        }
    }
}