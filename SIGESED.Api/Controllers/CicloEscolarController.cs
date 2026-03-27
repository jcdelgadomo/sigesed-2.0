using Microsoft.AspNetCore.Mvc;
using SIGESED.Core.Entities;
using SIGESED.Core.Interfaces;
using SIGESED.Core.DTOs.CicloEscolar;

namespace SIGESED.Api.Controllers
{
    [ApiController]
    [Route("api/cicloescolar")]
    public class CicloEscolarController : ControllerBase
    {
        private readonly ICicloEscolarRepository _cicloEscolarRepository;

        public CicloEscolarController(ICicloEscolarRepository cicloEscolarRepository)
        {
            _cicloEscolarRepository = cicloEscolarRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetCiclos()
        {
            var ciclos = await _cicloEscolarRepository.GetAllAsync();

            var result = ciclos.Select(c => new CicloEscolarReadDTO
            {
                Id = c.id,
                FechaInicio = c.fecha_inicio,
                FechaCierre = c.fecha_cierre,
                Activo = c.activo,
                FechaCreacion = c.fecha_creacion,
                FechaModificacion = c.fecha_modificacion
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCiclo(string id)
        {
            var ciclo = await _cicloEscolarRepository.GetByIdAsync(id);
            if (ciclo == null) return NotFound();

            var result = new CicloEscolarReadDTO
            {
                Id = ciclo.id,
                FechaInicio = ciclo.fecha_inicio,
                FechaCierre = ciclo.fecha_cierre,
                Activo = ciclo.activo,
                FechaCreacion = ciclo.fecha_creacion,
                FechaModificacion = ciclo.fecha_modificacion
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCiclo([FromBody] CicloEscolarCreateDTO nuevoCiclo)
        {
            var ciclo = new ciclo_escolar
            {
                id = nuevoCiclo.Id,
                fecha_inicio = nuevoCiclo.FechaInicio,
                fecha_cierre = nuevoCiclo.FechaCierre,
                activo = nuevoCiclo.Activo,
                fecha_creacion = DateTime.Now,
                fecha_modificacion = DateTime.Now
            };

            await _cicloEscolarRepository.AddAsync(ciclo);

            var result = new CicloEscolarReadDTO
            {
                Id = ciclo.id,
                FechaInicio = ciclo.fecha_inicio,
                FechaCierre = ciclo.fecha_cierre,
                Activo = ciclo.activo,
                FechaCreacion = ciclo.fecha_creacion,
                FechaModificacion = ciclo.fecha_modificacion
            };

            return CreatedAtAction(nameof(GetCiclo), new { id = ciclo.id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCiclo(string id, [FromBody] CicloEscolarUpdateDTO cicloDTO)
        {
            var existente = await _cicloEscolarRepository.GetByIdAsync(id);
            if (existente == null) return NotFound();

            existente.fecha_inicio = cicloDTO.FechaInicio;
            existente.fecha_cierre = cicloDTO.FechaCierre;
            existente.activo = cicloDTO.Activo;
            existente.fecha_modificacion = DateTime.Now;

            await _cicloEscolarRepository.UpdateAsync(existente);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCiclo(string id)
        {
            var existente = await _cicloEscolarRepository.GetByIdAsync(id);
            if (existente == null) return NotFound();

            await _cicloEscolarRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}