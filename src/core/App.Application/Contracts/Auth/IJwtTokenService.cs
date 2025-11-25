using App.Domain.Entities;
using System.Security.Claims;

namespace App.Application.Contracts.Auth
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(User user, List<string> permissions);
        string GenerateRefreshToken();
        ClaimsPrincipal? ValidateToken(string token);
        Guid? GetUserIdFromToken(string token);
    }
}
