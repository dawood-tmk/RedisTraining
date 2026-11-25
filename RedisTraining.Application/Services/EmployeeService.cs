using RedisTraining.Application.DTOs;
using RedisTraining.Application.Interfaces;
using RedisTraining.Domain.Entities;

namespace RedisTraining.Application.Services;

public sealed class EmployeeService(
    IEmployeeRepository repository,
    ICacheService cacheService) : IEmployeeService
{
    private const string AllEmployeesCacheKey = "employees:all";
    private static string EmployeeCacheKey(Guid id) => $"employees:{id}";

    public async Task<IReadOnlyList<EmployeeDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var cached = await cacheService.GetAsync<List<EmployeeDto>>(AllEmployeesCacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var employees = await repository.GetAllAsync(cancellationToken);
        var result = employees.Select(Map).ToList();
        await cacheService.SetAsync(AllEmployeesCacheKey, result, cancellationToken: cancellationToken);
        return result;
    }

    public async Task<EmployeeDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cacheKey = EmployeeCacheKey(id);
        var cached = await cacheService.GetAsync<EmployeeDto>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var employee = await repository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return null;
        }

        var result = Map(employee);
        await cacheService.SetAsync(cacheKey, result, cancellationToken: cancellationToken);
        return result;
    }

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken = default)
    {
        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            Department = request.Department.Trim()
        };

        await repository.AddAsync(employee, cancellationToken);
        await cacheService.RemoveAsync(AllEmployeesCacheKey, cancellationToken);
        return Map(employee);
    }

    public async Task<EmployeeDto?> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await repository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return null;
        }

        employee.FirstName = request.FirstName.Trim();
        employee.LastName = request.LastName.Trim();
        employee.Email = request.Email.Trim();
        employee.Department = request.Department.Trim();

        await repository.UpdateAsync(employee, cancellationToken);
        await cacheService.RemoveAsync(AllEmployeesCacheKey, cancellationToken);
        await cacheService.RemoveAsync(EmployeeCacheKey(id), cancellationToken);
        return Map(employee);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await repository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return false;
        }

        await repository.DeleteAsync(employee, cancellationToken);
        await cacheService.RemoveAsync(AllEmployeesCacheKey, cancellationToken);
        await cacheService.RemoveAsync(EmployeeCacheKey(id), cancellationToken);
        return true;
    }

    private static EmployeeDto Map(Employee employee) => new()
    {
        Id = employee.Id,
        FirstName = employee.FirstName,
        LastName = employee.LastName,
        Email = employee.Email,
        Department = employee.Department
    };
}
