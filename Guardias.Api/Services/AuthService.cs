using Guardias.Api.Repositories;
using Guardias.Shared.DTOs.Auth;

namespace Guardias.Api.Services;

public class AuthService
{
    private readonly UserRepository _userRepository;

    public AuthService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);

        if (user is null)
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "Usuario no encontrado"
            };
        }

        if (!user.IsActive)
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "Usuario inactivo"
            };
        }

        if (user.PasswordHash != request.Password)
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "Contraseña incorrecta"
            };
        }

        return new LoginResponseDto
        {
            Success = true,
            Message = "Login correcto",
            Token = "token-demo",
            User = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role
            }
        };
    }
}
