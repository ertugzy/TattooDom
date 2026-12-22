using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TatooDom.Api.Models;

namespace TatooDom.Api.Data;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Utilisateurs> Utilisateurs { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Utilisateurs>()
            .HasOne(u => u.CompteIdentity)
            .WithOne()
            .HasForeignKey<Utilisateurs>(u => u.IdIdentity);

        builder.Entity<Utilisateurs>()
            .Property(u => u.DateEnregistrement)
            .HasDefaultValueSql("NOW()");
    }
}