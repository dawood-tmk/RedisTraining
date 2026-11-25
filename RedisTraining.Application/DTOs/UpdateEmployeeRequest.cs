using System.ComponentModel.DataAnnotations;

namespace RedisTraining.Application.DTOs;

public sealed class UpdateEmployeeRequest
{
    [Required, MaxLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; init; } = string.Empty;

    [Required, EmailAddress, MaxLength(320)]
    public string Email { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string Department { get; init; } = string.Empty;
}
