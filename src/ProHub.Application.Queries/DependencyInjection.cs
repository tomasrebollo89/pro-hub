using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ProHub.Application.Queries;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationQueries(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        return services;
    }
}
