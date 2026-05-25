using System.Net.Http.Json;
using Guardias.Shared.DTOs.Auth;

namespace Guardias.Mobile.Services;

public class AuthApiService
{
    private readonly HttpClient _httpClient;

    private const string BaseUrl = "http://localhost:5101/api/";
    public AuthApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "Auth/login",
                request);

            if (!response.IsSuccessStatusCode)
            {
                return new LoginResponseDto
                {
                    Success = false,
                    Message = "Error de autenticación"
                };
            }

            return await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        }
        catch (Exception ex)
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = ex.Message
            };
        }
    }
}