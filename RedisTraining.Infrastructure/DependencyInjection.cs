using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RedisTraining.Application.Interfaces;
using RedisTraining.Infrastructure.Caching;
using RedisTraining.Infrastructure.Persistence;
using RedisTraining.Infrastructure.Repositories;

namespace RedisTraining.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\mssqllocaldb;Database=RedisTraining;Trusted_Connection=True;TrustServerCertificate=True";

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<ICacheService, MemoryCacheService>();

        return services;
    }
}
