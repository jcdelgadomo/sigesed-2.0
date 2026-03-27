using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SIGESED.API.Controllers
{
    [Authorize(Roles = "super_admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {

        [HttpGet]
        public IActionResult ObtenerUsuarios()
        {
            return Ok("Lista de usuarios");
        }

    }
}