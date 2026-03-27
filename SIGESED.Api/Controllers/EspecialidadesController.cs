using Microsoft.AspNetCore.Mvc;
using SIGESED.Core.Entities;
using SIGESED.Core.Interfaces;
using SIGESED.Core.DTOs.Especialidades;

namespace SIGESED.Api.Controllers
{
    [ApiController]
    [Route("api/especialidades")]
    public class EspecialidadesController : ControllerBase
    {
        private readonly IEspecialidadRepository _especialidadRepository;

        public EspecialidadesController(IEspecialidadRepository especialidadRepository)
        {
            _especialidadRepository = especialidadRepository;
        }

        // ==========================================
        // Obtener todas las especialidades
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetEspecialidades()
        {
            var especialidades = await _especialidadRepository.GetAllAsync();

            var dto = especialidades.Select(e => new EspecialidadReadDTO
            {
                Id = e.id,
                Clave = e.clave,
                Nombre = e.nombre,
                FechaCreacion = e.fecha_creacion,
                FechaModificacion = e.fecha_modificacion,
                Grupos = e.grupos?.Select(g => g.nombre).ToList()
            });

            return Ok(dto);
        }

        // ==========================================
        // Obtener especialidad por id
        // ==========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEspecialidad(int id)
        {
            var especialidad = await _especialidadRepository.GetByIdAsync(id);

            if (especialidad == null)
                return NotFound();

            var dto = new EspecialidadReadDTO
            {
                Id = especialidad.id,
                Clave = especialidad.clave,
                Nombre = especialidad.nombre,
                FechaCreacion = especialidad.fecha_creacion,
                FechaModificacion = especialidad.fecha_modificacion,
                Grupos = especialidad.grupos?.Select(g => g.nombre).ToList()
            };

            return Ok(dto);
        }

        // ==========================================
        // Crear nueva especialidad
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> CreateEspecialidad([FromBody] EspecialidadCreateDTO nuevaEspecialidad)
        {
            var entity = new especialidad
            {
                clave = nuevaEspecialidad.Clave,
                nombre = nuevaEspecialidad.Nombre,
                fecha_creacion = DateTime.Now,
                fecha_modificacion = DateTime.Now
            };

            await _especialidadRepository.AddAsync(entity);

            var dto = new EspecialidadReadDTO
            {
                Id = entity.id,
                Clave = entity.clave,
                Nombre = entity.nombre,
                FechaCreacion = entity.fecha_creacion,
                FechaModificacion = entity.fecha_modificacion,
                Grupos = null
            };

            return CreatedAtAction(
                nameof(GetEspecialidad),
                new { id = entity.id },
                dto
            );
        }

        // ==========================================
        // Actualizar especialidad
        // ==========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEspecialidad(int id, [FromBody] EspecialidadUpdateDTO especialidadActualizada)
        {
            if (id != especialidadActualizada.Id)
                return BadRequest();

            var existente = await _especialidadRepository.GetByIdAsync(id);

            if (existente == null)
                return NotFound();

            existente.clave = especialidadActualizada.Clave;
            existente.nombre = especialidadActualizada.Nombre;
            existente.fecha_modificacion = DateTime.Now;

            await _especialidadRepository.UpdateAsync(existente);

            return NoContent();
        }

        // ==========================================
        // Eliminar especialidad
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEspecialidad(int id)
        {
            var existente = await _especialidadRepository.GetByIdAsync(id);

            if (existente == null)
                return NotFound();

            await _especialidadRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}