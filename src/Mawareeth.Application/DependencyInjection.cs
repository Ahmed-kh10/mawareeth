using System.Reflection;
using Mawareeth.Application.Behaviors;
using Mawareeth.Domain.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Mawareeth.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddTransient(typeof(MediatR.IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddScoped<IInheritanceCalculator, InheritanceCalculator>();

        return services;
    }
}