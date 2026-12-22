using Microsoft.AspNetCore.Identity;
using TatooDom.Api.Dtos;

namespace TatooDom.Api.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterAsync(AuthRequest request);
        Task<bool> LoginAsync(AuthRequest request);
        Task LogoutAsync();
    }
}
