using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Exceptions;
using QueueFlow.Data;
using QueueFlow.Features.Auth.Entities;
using QueueFlow.Features.Auth.Enums;
using QueueFlow.Features.Employees.DTOs;
using QueueFlow.Features.Employees.Entities;

namespace QueueFlow.Features.Employees.Services;

public class EmployeeService(
    QueueFlowDbContext context,
    IPasswordHasher<User> passwordHasher,
    ILogger<EmployeeService> logger) : IEmployeeService
{
    public async Task<EmployeeResponse> CreateAsync(
        Guid providerId,
        CreateEmployeeRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var emailExists = await context.Users
            .AnyAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (emailExists)
        {
            throw new ConflictException("A user with this email already exists.");
        }

        var user = new User
        {
            Email = normalizedEmail,
            Role = UserRole.Employee,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        var employee = new Employee
        {
            ProviderId = providerId,
            User = user,
            FullName = request.FullName.Trim(),
            JobTitle = request.JobTitle.Trim(),
            IsActive = true
        };

        context.Employees.Add(employee);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Employee created. EmployeeId: {EmployeeId}, ProviderId: {ProviderId}",
            employee.Id,
            providerId);

        return MapToResponse(employee, user.Email);
    }

    public async Task<List<EmployeeResponse>> GetAllByProviderAsync(
        Guid providerId,
        CancellationToken cancellationToken = default)
    {
        return await context.Employees
            .AsNoTracking()
            .Where(e => e.ProviderId == providerId)
            .OrderBy(e => e.FullName)
            .Select(e => new EmployeeResponse
            {
                Id = e.Id,
                ProviderId = e.ProviderId,
                UserId = e.UserId,
                FullName = e.FullName,
                JobTitle = e.JobTitle,
                Email = e.User != null ? e.User.Email : null,
                IsActive = e.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<EmployeeResponse> GetByIdAsync(
        Guid providerId,
        Guid employeeId,
        CancellationToken cancellationToken = default)
    {
        var employee = await context.Employees
            .AsNoTracking()
            .Include(e => e.User)
            .FirstOrDefaultAsync(
                e => e.Id == employeeId && e.ProviderId == providerId,
                cancellationToken);

        if (employee is null)
        {
            throw new NotFoundException($"Employee with ID '{employeeId}' was not found.");
        }

        return MapToResponse(employee, employee.User?.Email);
    }

    public async Task<EmployeeResponse> UpdateAsync(
        Guid providerId,
        Guid employeeId,
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken = default)
    {
        var employee = await context.Employees
            .Include(e => e.User)
            .FirstOrDefaultAsync(
                e => e.Id == employeeId && e.ProviderId == providerId,
                cancellationToken);

        if (employee is null)
        {
            throw new NotFoundException($"Employee with ID '{employeeId}' was not found.");
        }

        employee.FullName = request.FullName.Trim();
        employee.JobTitle = request.JobTitle.Trim();
        employee.IsActive = request.IsActive;

        if (employee.User is not null)
        {
            employee.User.IsActive = request.IsActive;
        }

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Employee updated. EmployeeId: {EmployeeId}, ProviderId: {ProviderId}",
            employee.Id,
            providerId);

        return MapToResponse(employee, employee.User?.Email);
    }

    public async Task DeleteAsync(
        Guid providerId,
        Guid employeeId,
        CancellationToken cancellationToken = default)
    {
        var employee = await context.Employees
            .Include(e => e.User)
            .FirstOrDefaultAsync(
                e => e.Id == employeeId && e.ProviderId == providerId,
                cancellationToken);

        if (employee is null)
        {
            throw new NotFoundException($"Employee with ID '{employeeId}' was not found.");
        }

        if (employee.User is not null)
        {
            context.Users.Remove(employee.User);
        }

        context.Employees.Remove(employee);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Employee deleted. EmployeeId: {EmployeeId}, ProviderId: {ProviderId}",
            employeeId,
            providerId);
    }

    private static EmployeeResponse MapToResponse(Employee employee, string? email)
    {
        return new EmployeeResponse
        {
            Id = employee.Id,
            ProviderId = employee.ProviderId,
            UserId = employee.UserId,
            FullName = employee.FullName,
            JobTitle = employee.JobTitle,
            Email = email,
            IsActive = employee.IsActive
        };
    }
}
