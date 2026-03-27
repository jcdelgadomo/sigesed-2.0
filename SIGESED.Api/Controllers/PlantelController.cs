using Microsoft.AspNetCore.Mvc;
using SIGESED.Core.DTOs.Planteles;
using SIGESED.Core.Entities;
using SIGESED.Core.Interfaces;

namespace SIGESED.Api.Controllers
{
    [ApiController]
    [Route("api/plantel")]
    public class PlantelController : ControllerBase
    {
        private readonly IPlantelRepository _plantelRepository;

        public PlantelController(IPlantelRepository plantelRepository)
        {
            _plantelRepository = plantelRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetPlanteles()
        {
            var planteles = await _plantelRepository.GetAllAsync();

            var result = planteles.Select(p => new PlantelReadDTO
            {
                Id = p.id,
                Nombre = p.nombre,
                Direccion = p.direccion,
                Telefono = p.telefono,
                Activo = p.activo,
                FechaCreacion = p.fecha_creacion,
                FechaModificacion = p.fecha_modificacion
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlantel(int id)
        {
            var plantel = await _plantelRepository.GetByIdAsync(id);
            if (plantel == null) return NotFound();

            var result = new PlantelReadDTO
            {
                Id = plantel.id,
                Nombre = plantel.nombre,
                Direccion = plantel.direccion,
                Telefono = plantel.telefono,
                Activo = plantel.activo,
                FechaCreacion = plantel.fecha_creacion,
                FechaModificacion = plantel.fecha_modificacion
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePlantel([FromBody] PlantelCreateDTO nuevoPlantel)
        {
            var plantel = new plantel
            {
                nombre = nuevoPlantel.Nombre,
                direccion = nuevoPlantel.Direccion,
                telefono = nuevoPlantel.Telefono,
                activo = nuevoPlantel.Activo,
                fecha_creacion = DateTime.Now,
                fecha_modificacion = DateTime.Now
            };

            await _plantelRepository.AddAsync(plantel);

            return CreatedAtAction(
                nameof(GetPlantel),
                new { id = plantel.id },
                plantel
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlantel(int id, [FromBody] PlantelUpdateDTO plantelActualizado)
        {
            var existente = await _plantelRepository.GetByIdAsync(id);
            if (existente == null) return NotFound();

            existente.nombre = plantelActualizado.Nombre;
            existente.direccion = plantelActualizado.Direccion;
            existente.telefono = plantelActualizado.Telefono;
            existente.activo = plantelActualizado.Activo;
            existente.fecha_modificacion = DateTime.Now;

            await _plantelRepository.UpdateAsync(existente);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlantel(int id)
        {
            var existente = await _plantelRepository.GetByIdAsync(id);
            if (existente == null) return NotFound();

            await _plantelRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}