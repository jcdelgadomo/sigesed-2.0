using Microsoft.AspNetCore.Mvc;
using SIGESED.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace SIGESED.Api.Controllers
{
    [ApiController]
    [Route("api/testdata")]
    public class TestDataController : ControllerBase
    {
        private readonly SigesedDbContext _context;

        public TestDataController(SigesedDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // Obtener todos los alumnos
        // ==========================================
        [HttpGet("alumnos")]
        public IActionResult GetAlumnos()
        {
            var alumnos = _context.alumnos
                .Include(a => a.grupo)
                .Include(a => a.plantel)
                .Select(a => new
                {
                    a.id,
                    a.nombres,
                    a.a_paterno,
                    a.a_materno,
                    a.telefono,
                    a.correo,
                    grupo_codigo = a.grupo.codigo_grupo,
                    grupo_nombre = a.grupo.nombre,
                    plantel_nombre = a.plantel.nombre
                })
                .ToList();

            return Ok(alumnos);
        }

        // ==========================================
        // Obtener todos los grupos
        // ==========================================
        [HttpGet("grupos")]
        public IActionResult GetGrupos()
        {
            var grupos = _context.grupos
                .Include(g => g.especialidad)
                .Include(g => g.plantel)
                .Select(g => new
                {
                    g.id,
                    g.codigo_grupo,
                    g.nombre,
                    especialidad = g.especialidad.nombre,
                    plantel = g.plantel.nombre,
                    g.activo
                })
                .ToList();

            return Ok(grupos);
        }

        // ==========================================
        // Obtener especialidades
        // ==========================================
        [HttpGet("especialidades")]
        public IActionResult GetEspecialidades()
        {
            var especialidades = _context.especialidades
                .Select(e => new
                {
                    e.id,
                    e.clave,
                    e.nombre,
                    e.fecha_creacion,
                    e.fecha_modificacion
                })
                .ToList();

            return Ok(especialidades);
        }
    }
}