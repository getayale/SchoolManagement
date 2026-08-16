using SchoolManagement.Application.Auth.DTOs;

namespace SchoolManagement.Application.Auth;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(
        RegisterRequest request);

    Task<AuthResponse> LoginAsync(
        LoginRequest request);
}