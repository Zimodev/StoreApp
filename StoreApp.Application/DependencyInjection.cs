using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace StoreApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(ApplicationAssemblyMarker).Assembly));

        services.AddAutoMapper(
            typeof(ApplicationAssemblyMarker).Assembly);

        services.AddValidatorsFromAssembly(
            typeof(ApplicationAssemblyMarker).Assembly);

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(ValidationBehavior<,>)
        );

        return services;
    }
}
