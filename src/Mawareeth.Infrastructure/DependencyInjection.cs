using Mawareeth.Application.Interfaces;
using Mawareeth.Infrastructure.Identity;
using Mawareeth.Infrastructure.Persistence;
using Mawareeth.Infrastructure.Repositories;
using Mawareeth.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Mawareeth.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<MawareethDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IInheritanceCaseRepository, InheritanceCaseRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IIdentityService, IdentityService>();

        services.AddDataProtection();

        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequiredLength = 8;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<MawareethDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }
}