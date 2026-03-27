using SIGESED.Core.Entities;

namespace SIGESED.Core.Interfaces
{
    public interface ICicloEscolarRepository
    {
        Task<IEnumerable<ciclo_escolar>> GetAllAsync();

        Task<ciclo_escolar?> GetByIdAsync(string id);

        Task<ciclo_escolar> AddAsync(ciclo_escolar ciclo);

        Task UpdateAsync(ciclo_escolar ciclo);

        Task DeleteAsync(string id);
    }
}