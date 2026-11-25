using Microsoft.EntityFrameworkCore;
using RedisTraining.Domain.Entities;

namespace RedisTraining.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(employee => employee.Id);
            entity.Property(employee => employee.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(employee => employee.LastName).HasMaxLength(100).IsRequired();
            entity.Property(employee => employee.Email).HasMaxLength(320).IsRequired();
            entity.HasIndex(employee => employee.Email).IsUnique();
            entity.Property(employee => employee.Department).HasMaxLength(100).IsRequired();
        });
    }
}
