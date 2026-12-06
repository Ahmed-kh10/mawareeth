using Mawareeth.Domain.Entities;
using Mawareeth.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Mawareeth.Infrastructure.Persistence;

public sealed class MawareethDbContext : IdentityDbContext<ApplicationUser>
{
    public MawareethDbContext(DbContextOptions<MawareethDbContext> options) : base(options) { }

    public DbSet<InheritanceCase> InheritanceCases => Set<InheritanceCase>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // مهم جدًا — ده اللي بيبني جداول Identity (Users, Roles...)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MawareethDbContext).Assembly);
    }
}