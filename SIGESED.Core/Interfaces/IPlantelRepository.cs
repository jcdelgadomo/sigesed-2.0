using SIGESED.Core.Entities;

namespace SIGESED.Core.Interfaces
{
    public interface IPlantelRepository
    {
        Task<IEnumerable<plantel>> GetAllAsync();

        Task<plantel?> GetByIdAsync(int id);

        Task<plantel> AddAsync(plantel plantel);

        Task UpdateAsync(plantel plantel);

        Task DeleteAsync(int id);
    }
}