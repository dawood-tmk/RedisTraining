using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RedisTraining.Application.Interfaces;
using RedisTraining.Application.Services;
using RedisTraining.Infrastructure;

namespace RedisTraining.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRedisTrainingServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddInfrastructure(configuration);
        return services;
    }
}
