using SIGESED.Core.DTOs.Auth;

namespace SIGESED.Core.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDTO?> LoginAsync(LoginDTO loginDto);

        Task<AuthResponseDTO?> RegisterAsync(RegisterDTO registerDto);
    }
}