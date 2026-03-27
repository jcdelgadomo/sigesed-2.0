using SIGESED.Core.Entities;

namespace SIGESED.Core.Interfaces
{
    public interface IAlumnoRepository
    {
        Task<IEnumerable<alumno>> GetAllAsync();

        Task<alumno?> GetByIdAsync(string id);

        Task<alumno> AddAsync(alumno alumno);

        Task UpdateAsync(alumno alumno);

        Task DeleteAsync(string id);
    }
}