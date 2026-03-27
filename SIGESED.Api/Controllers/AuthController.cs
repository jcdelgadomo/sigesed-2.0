using Microsoft.AspNetCore.Mvc;
using SIGESED.Core.DTOs.Auth;
using SIGESED.Core.Interfaces;

namespace SIGESED.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Login de usuario
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
        {
            if (loginDto == null)
                return BadRequest("Datos de login inválidos.");

            var result = await _authService.LoginAsync(loginDto);

            if (result == null)
                return Unauthorized("Email o contraseña incorrectos.");

            return Ok(result);
        }

        /// <summary>
        /// Registro de usuario
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDto)
        {
            if (registerDto == null)
                return BadRequest("Datos de registro inválidos.");

            var result = await _authService.RegisterAsync(registerDto);

            if (result == null)
                return Conflict("El email ya está registrado.");

            return Ok(result);
        }
    }
}