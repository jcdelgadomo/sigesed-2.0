using SIGESED.Core.Entities;

namespace SIGESED.Core.Interfaces
{
    public interface IGrupoRepository
    {
        Task<IEnumerable<grupo>> GetAllAsync();

        Task<grupo?> GetByIdAsync(int id);

        Task<grupo> AddAsync(grupo grupo);

        Task UpdateAsync(grupo grupo);

        Task DeleteAsync(int id);
    }
}