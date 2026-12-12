using BookingApi.Application.DTO.Auth;

namespace BookingApi.Application.Services.Auth;

public interface IAuthService
{
    Task RegisterAsync(RegisterRequest request);
    Task ConfirmEmailAsync(string token);
    Task<AuthResponse> LoginAsync(LoginRequest request);
}
