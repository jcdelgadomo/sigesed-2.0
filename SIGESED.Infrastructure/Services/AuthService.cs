using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SIGESED.Core.DTOs.Auth;
using SIGESED.Core.Entities;
using SIGESED.Core.Interfaces;
using SIGESED.Infrastructure.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SIGESED.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly SigesedDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(SigesedDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<AuthResponseDTO?> LoginAsync(LoginDTO loginDto)
        {
            var usuario = await _context.usuarios
                .Include(u => u.usuario_roles)
                .ThenInclude(ur => ur.rol)
                .FirstOrDefaultAsync(u => u.email == loginDto.Email);

            if (usuario == null)
                return null;

            if (!usuario.activo)
                return null;

            bool passwordValido = false;

            try
            {
                // Caso normal (hash BCrypt)
                if (usuario.password_hash.StartsWith("$2"))
                {
                    passwordValido = BCrypt.Net.BCrypt.Verify(loginDto.Password, usuario.password_hash);
                }
                else
                {
                    // 🔥 Caso legacy (texto plano)
                    if (usuario.password_hash == loginDto.Password)
                    {
                        passwordValido = true;

                        // 🔥 Migración automática a hash
                        usuario.password_hash = BCrypt.Net.BCrypt.HashPassword(loginDto.Password);
                        _context.usuarios.Update(usuario);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            catch
            {
                return null;
            }

            if (!passwordValido)
                return null;

            var roles = usuario.usuario_roles
                .Select(ur => ur.rol.nombre)
                .ToList();

            var token = GenerarToken(usuario, roles);

            return new AuthResponseDTO
            {
                Token = token,
                Nombre = usuario.nombre,
                Email = usuario.email,
                Roles = roles
            };
        }

        public async Task<AuthResponseDTO?> RegisterAsync(RegisterDTO registerDto)
        {
            var existe = await _context.usuarios
                .AnyAsync(u => u.email == registerDto.Email);

            if (existe)
                return null;

            var hash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            var usuario = new usuario
            {
                nombre = registerDto.Nombre,
                email = registerDto.Email,
                password_hash = hash,
                activo = true,
                fecha_creacion = DateTime.UtcNow,
                fecha_modificacion = DateTime.UtcNow
            };

            _context.usuarios.Add(usuario);

            await _context.SaveChangesAsync();

            var token = GenerarToken(usuario, new List<string>());

            return new AuthResponseDTO
            {
                Token = token,
                Nombre = usuario.nombre,
                Email = usuario.email,
                Roles = new List<string>()
            };
        }

        private string GenerarToken(usuario usuario, List<string> roles)
        {
            var jwtSettings = _configuration.GetSection("Jwt");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.id.ToString()),
                new Claim(ClaimTypes.Name, usuario.nombre),
                new Claim(ClaimTypes.Email, usuario.email)
            };

            foreach (var rol in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, rol));
            }

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(jwtSettings["ExpireMinutes"])
                ),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}