using Microsoft.AspNetCore.Identity;
using TatooDom.Api.Data;
using TatooDom.Api.Dtos;
using TatooDom.Api.Interfaces;
using TatooDom.Api.Migrations;
using TatooDom.Api.Models;

public class AuthService : IAuthService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly AppDbContext _db;
    public AuthService(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, AppDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
    }
    public async Task<IdentityResult> RegisterAsync(AuthRequest request)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        var user = new IdentityUser { UserName = request.Email, Email = request.Email };
        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded) return result;

        var utilisateur = new Utilisateurs { IdIdentity = user.Id , Email = request.Email };
        _db.Utilisateurs.Add(utilisateur);
        await _db.SaveChangesAsync();

        await transaction.CommitAsync();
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