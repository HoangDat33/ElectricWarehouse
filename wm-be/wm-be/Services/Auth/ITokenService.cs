using System.Security.Claims;

namespace wm_be.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(Guid userId, string username, string roleName);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
