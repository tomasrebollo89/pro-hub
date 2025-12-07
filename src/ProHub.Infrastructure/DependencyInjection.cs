using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProHub.Domain.Interfaces.Authentication;
using ProHub.Domain.Interfaces.Persistence;
using ProHub.Domain.Interfaces.Persistence.Repositories;
using ProHub.Domain.Interfaces.Validation;
using ProHub.Infrastructure.Authentication;
using ProHub.Infrastructure.Persistence.Users;
using ProHub.Infrastructure.Validation;
using StackExchange.Redis;

namespace ProHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure DbContext
        services.AddDbContext<ProHubDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ProHubDbContext).Assembly.FullName)));

        services.AddDbContext<ProHubDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("ProHubDatabase")));

        // Register repositories
        services.AddScoped<IUsersRepository, UsersRepository>();
        services.AddScoped<IProfessionalSkillsRepository, ProfessionalSkillsRepository>();
        services.AddScoped<IProfessionalsRepository, ProfessionalsRepository>();

        // Register Unit of work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Register validators
        services.AddScoped<IEmailUniquenessChecker, EmailUniquenessChecker>();

        // TODO: Redis installation and usage
        // var redisConn = configuration.GetSection("Redis")["ConnectionString"] ?? "localhost:6379";
        // var multiplexer = ConnectionMultiplexer.Connect(redisConn);
        // services.AddSingleton<IConnectionMultiplexer>(multiplexer);
        services.AddSingleton<ITokenStore, InMemoryTokenStore>();

        return services;
    }
}