using Microsoft.AspNetCore.Identity;
using TatooDom.Api.Dtos;
using TatooDom.Api.Interfaces;

public class AuthService : IAuthService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    public AuthService(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }
    public async Task<IdentityResult> RegisterAsync(AuthRequest request)
    {
        var user = new IdentityUser { UserName = request.Email, Email = request.Email };
        var result = await _userManager.CreateAsync(user, request.Password);
        return result;
    }
    public async Task<bool> LoginAsync(AuthRequest request)
    {
        var result = await _signInManager.PasswordSignInAsync(request.Email, request.Password, false, false);
        return result.Succeeded;
    }
    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }
}