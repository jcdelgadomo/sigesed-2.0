using Microsoft.AspNetCore.Mvc;
using SIGESED.Core.Entities;
using SIGESED.Core.Interfaces;
using SIGESED.Core.DTOs.Grupos; // Asegúrate de que los DTOs estén en este namespace

namespace SIGESED.Api.Controllers
{
    [ApiController]
    [Route("api/grupos")]
    public class GruposController : ControllerBase
    {
        private readonly IGrupoRepository _grupoRepository;

        public GruposController(IGrupoRepository grupoRepository)
        {
            _grupoRepository = grupoRepository;
        }

        // ==========================================
        // Obtener todos los grupos
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetGrupos()
        {
            var grupos = await _grupoRepository.GetAllAsync();

            // Mapear a DTO de lectura
            var gruposDTO = grupos.Select(g => new GrupoReadDTO
            {
                Id = g.id,
                CodigoGrupo = g.codigo_grupo,
                Nombre = g.nombre,
                PlantelId = g.plantel_id,
                PlantelNombre = g.plantel?.nombre ?? string.Empty,
                EspecialidadId = g.especialidad_id,
                EspecialidadNombre = g.especialidad?.nombre ?? string.Empty,
                Activo = g.activo,
                FechaCreacion = g.fecha_creacion,
                FechaModificacion = g.fecha_modificacion
            }).ToList();

            return Ok(gruposDTO);
        }

        // ==========================================
        // Obtener grupo por id
        // ==========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGrupo(int id)
        {
            var grupo = await _grupoRepository.GetByIdAsync(id);

            if (grupo == null)
                return NotFound();

            var grupoDTO = new GrupoReadDTO
            {
                Id = grupo.id,
                CodigoGrupo = grupo.codigo_grupo,
                Nombre = grupo.nombre,
                PlantelId = grupo.plantel_id,
                PlantelNombre = grupo.plantel?.nombre ?? string.Empty,
                EspecialidadId = grupo.especialidad_id,
                EspecialidadNombre = grupo.especialidad?.nombre ?? string.Empty,
                Activo = grupo.activo,
                FechaCreacion = grupo.fecha_creacion,
                FechaModificacion = grupo.fecha_modificacion
            };

            return Ok(grupoDTO);
        }

        // ==========================================
        // Crear grupo
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> CreateGrupo([FromBody] GrupoCreateDTO nuevoGrupo)
        {
            var grupo = new grupo
            {
                codigo_grupo = nuevoGrupo.CodigoGrupo,
                nombre = nuevoGrupo.Nombre,
                plantel_id = nuevoGrupo.PlantelId,
                especialidad_id = nuevoGrupo.EspecialidadId,
                activo = nuevoGrupo.Activo,
                fecha_creacion = DateTime.Now,
                fecha_modificacion = DateTime.Now
            };

            await _grupoRepository.AddAsync(grupo);

            return CreatedAtAction(
                nameof(GetGrupo),
                new { id = grupo.id },
                grupo
            );
        }

        // ==========================================
        // Actualizar grupo
        // ==========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGrupo(int id, [FromBody] GrupoUpdateDTO grupoActualizadoDTO)
        {
            var existente = await _grupoRepository.GetByIdAsync(id);

            if (existente == null)
                return NotFound();

            // Mapear DTO a entidad existente
            existente.codigo_grupo = grupoActualizadoDTO.CodigoGrupo;
            existente.nombre = grupoActualizadoDTO.Nombre;
            existente.plantel_id = grupoActualizadoDTO.PlantelId;
            existente.especialidad_id = grupoActualizadoDTO.EspecialidadId;
            existente.activo = grupoActualizadoDTO.Activo;
            existente.fecha_modificacion = DateTime.Now;

            await _grupoRepository.UpdateAsync(existente);

            return NoContent();
        }

        // ==========================================
        // Eliminar grupo
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGrupo(int id)
        {
            var existente = await _grupoRepository.GetByIdAsync(id);

            if (existente == null)
                return NotFound();

            await _grupoRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}