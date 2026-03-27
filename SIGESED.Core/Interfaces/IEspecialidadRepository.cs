using SIGESED.Core.Entities;

namespace SIGESED.Core.Interfaces
{
    public interface IEspecialidadRepository
    {
        Task<IEnumerable<especialidad>> GetAllAsync();

        Task<especialidad?> GetByIdAsync(int id);

        Task<especialidad> AddAsync(especialidad especialidad);

        Task UpdateAsync(especialidad especialidad);

        Task DeleteAsync(int id);
    }
}