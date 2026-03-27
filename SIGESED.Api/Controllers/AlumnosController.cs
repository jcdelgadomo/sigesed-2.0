using Microsoft.AspNetCore.Mvc;
using SIGESED.Core.DTOs.Alumnos;
using SIGESED.Core.Entities;
using SIGESED.Core.Interfaces;

namespace SIGESED.Api.Controllers
{
    [ApiController]
    [Route("api/alumnos")]
    public class AlumnosController : ControllerBase
    {
        private readonly IAlumnoRepository _alumnoRepository;

        public AlumnosController(IAlumnoRepository alumnoRepository)
        {
            _alumnoRepository = alumnoRepository;
        }

        // ==========================================
        // Obtener todos los alumnos
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetAlumnos()
        {
            var alumnos = await _alumnoRepository.GetAllAsync();

            var alumnosDTO = alumnos.Select(a => new AlumnoReadDTO
            {
                Id = a.id,
                ApellidoPaterno = a.a_paterno,
                ApellidoMaterno = a.a_materno,
                Nombres = a.nombres,
                Telefono = a.telefono,
                Correo = a.correo,
                PlantelId = a.plantel_id,
                PlantelNombre = a.plantel?.nombre ?? string.Empty,
                GrupoId = a.grupo_id,
                GrupoNombre = a.grupo?.nombre ?? string.Empty,
                Activo = a.activo,
                FechaCreacion = a.fecha_creacion,
                FechaModificacion = a.fecha_modificacion
            }).ToList();

            return Ok(alumnosDTO);
        }

        // ==========================================
        // Obtener alumno por id
        // ==========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAlumno(string id)
        {
            var alumno = await _alumnoRepository.GetByIdAsync(id);
            if (alumno == null) return NotFound();

            var alumnoDTO = new AlumnoReadDTO
            {
                Id = alumno.id,
                ApellidoPaterno = alumno.a_paterno,
                ApellidoMaterno = alumno.a_materno,
                Nombres = alumno.nombres,
                Telefono = alumno.telefono,
                Correo = alumno.correo,
                PlantelId = alumno.plantel_id,
                PlantelNombre = alumno.plantel?.nombre ?? string.Empty,
                GrupoId = alumno.grupo_id,
                GrupoNombre = alumno.grupo?.nombre ?? string.Empty,
                Activo = alumno.activo,
                FechaCreacion = alumno.fecha_creacion,
                FechaModificacion = alumno.fecha_modificacion
            };

            return Ok(alumnoDTO);
        }

        // ==========================================
        // Crear alumno
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> CreateAlumno([FromBody] AlumnoCreateDTO nuevoAlumnoDTO)
        {
            var nuevoAlumno = new alumno
            {
                id = nuevoAlumnoDTO.Id,
                a_paterno = nuevoAlumnoDTO.ApellidoPaterno,
                a_materno = nuevoAlumnoDTO.ApellidoMaterno,
                nombres = nuevoAlumnoDTO.Nombres,
                telefono = nuevoAlumnoDTO.Telefono,
                correo = nuevoAlumnoDTO.Correo,
                plantel_id = nuevoAlumnoDTO.PlantelId,
                grupo_id = nuevoAlumnoDTO.GrupoId,
                activo = nuevoAlumnoDTO.Activo,
                fecha_creacion = DateTime.Now,
                fecha_modificacion = DateTime.Now
            };

            await _alumnoRepository.AddAsync(nuevoAlumno);

            return CreatedAtAction(nameof(GetAlumno), new { id = nuevoAlumno.id }, nuevoAlumnoDTO);
        }

        // ==========================================
        // Actualizar alumno
        // ==========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAlumno(string id, [FromBody] AlumnoUpdateDTO alumnoDTO)
        {
            var existente = await _alumnoRepository.GetByIdAsync(id);
            if (existente == null) return NotFound();

            existente.a_paterno = alumnoDTO.ApellidoPaterno;
            existente.a_materno = alumnoDTO.ApellidoMaterno;
            existente.nombres = alumnoDTO.Nombres;
            existente.telefono = alumnoDTO.Telefono;
            existente.correo = alumnoDTO.Correo;
            existente.plantel_id = alumnoDTO.PlantelId;
            existente.grupo_id = alumnoDTO.GrupoId;
            existente.activo = alumnoDTO.Activo;
            existente.fecha_modificacion = DateTime.Now;

            await _alumnoRepository.UpdateAsync(existente);

            return NoContent();
        }

        // ==========================================
        // Eliminar alumno
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlumno(string id)
        {
            var existente = await _alumnoRepository.GetByIdAsync(id);
            if (existente == null) return NotFound();

            await _alumnoRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}