using App.Application.Features.Auth;

namespace App.Application.Contracts.Auth
{
    public interface IAuthService
    {
        Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginRequestDto request);
        Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto request);
        Task<ServiceResult<AuthResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request);
        Task<ServiceResult> RevokeTokenAsync(string token);
        Task<ServiceResult> ChangePasswordAsync(Guid userId, ChangePasswordRequestDto request);
    }
}
