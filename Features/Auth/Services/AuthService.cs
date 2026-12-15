using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Exceptions;
using QueueFlow.Data;
using QueueFlow.Features.Auth.DTOs;
using QueueFlow.Features.Auth.Entities;
using QueueFlow.Features.Auth.Enums;
using QueueFlow.Features.Customers.Entities;
using QueueFlow.Features.Providers.Entities;

namespace QueueFlow.Features.Auth.Services;

public class AuthService(
    QueueFlowDbContext context,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokenService,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<AuthResponse> RegisterCustomerAsync(
        RegisterCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = NormalizeEmail(request.Email);

        await EnsureEmailIsAvailableAsync(normalizedEmail, cancellationToken);

        var user = new User
        {
            Email = normalizedEmail,
            Role = UserRole.Customer,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        var customer = new Customer
        {
            User = user,
            FullName = request.FullName.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            Email = normalizedEmail,
            CreatedAt = DateTime.UtcNow
        };

        context.Customers.Add(customer);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Customer registered. UserId: {UserId}, CustomerId: {CustomerId}", user.Id, customer.Id);

        return CreateAuthResponse(user, customer.Id);
    }

    public async Task<AuthResponse> RegisterProviderAsync(
        RegisterProviderRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = NormalizeEmail(request.Email);
        var phoneNumber = request.PhoneNumber.Trim();

        await EnsureEmailIsAvailableAsync(normalizedEmail, cancellationToken);

        var phoneExists = await context.Providers
            .AnyAsync(p => p.PhoneNumber == phoneNumber, cancellationToken);

        if (phoneExists)
        {
            throw new ConflictException("A provider with this phone number already exists.");
        }

        var user = new User
        {
            Email = normalizedEmail,
            Role = UserRole.Provider,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        var provider = new Provider
        {
            User = user,
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            PhoneNumber = phoneNumber,
            Address = request.Address.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Providers.Add(provider);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Provider registered. UserId: {UserId}, ProviderId: {ProviderId}", user.Id, provider.Id);

        return CreateAuthResponse(user, provider.Id);
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = NormalizeEmail(request.Email);

        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null || !user.IsActive)
        {
            throw new BadRequestException("Invalid email or password.");
        }

        var verificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        if (verificationResult == PasswordVerificationResult.Failed)
        {
            throw new BadRequestException("Invalid email or password.");
        }

        var actorId = await ResolveActorIdAsync(user, cancellationToken);

        logger.LogInformation("User logged in. UserId: {UserId}, Role: {Role}", user.Id, user.Role);

        return CreateAuthResponse(user, actorId);
    }

    public async Task<CurrentUserResponse> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null || !user.IsActive)
        {
            throw new NotFoundException("User was not found.");
        }

        var (actorId, providerId, displayName, phoneNumber) = user.Role switch
        {
            UserRole.Customer => await context.Customers
                .AsNoTracking()
                .Where(c => c.UserId == user.Id)
                .Select(c => new ValueTuple<Guid?, Guid?, string?, string?>(c.Id, null, c.FullName, c.PhoneNumber))
                .FirstOrDefaultAsync(cancellationToken),

            UserRole.Provider => await context.Providers
                .AsNoTracking()
                .Where(p => p.UserId == user.Id)
                .Select(p => new ValueTuple<Guid?, Guid?, string?, string?>(p.Id, p.Id, p.Name, p.PhoneNumber))
                .FirstOrDefaultAsync(cancellationToken),

            UserRole.Employee => await context.Employees
                .AsNoTracking()
                .Where(e => e.UserId == user.Id)
                .Select(e => new ValueTuple<Guid?, Guid?, string?, string?>(e.Id, e.ProviderId, e.FullName, null))
                .FirstOrDefaultAsync(cancellationToken),

            _ => (null, null, null, null)
        };

        return new CurrentUserResponse
        {
            UserId = user.Id,
            ActorId = actorId,
            ProviderId = providerId,
            Email = user.Email,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            DisplayName = displayName,
            PhoneNumber = phoneNumber
        };
    }

    private async Task EnsureEmailIsAvailableAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        var emailExists = await context.Users
            .AnyAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (emailExists)
        {
            throw new ConflictException("A user with this email already exists.");
        }
    }

    private async Task<Guid?> ResolveActorIdAsync(User user, CancellationToken cancellationToken)
    {
        return user.Role switch
        {
            UserRole.Customer => await context.Customers
                .Where(c => c.UserId == user.Id)
                .Select(c => (Guid?)c.Id)
                .FirstOrDefaultAsync(cancellationToken),

            UserRole.Provider => await context.Providers
                .Where(p => p.UserId == user.Id)
                .Select(p => (Guid?)p.Id)
                .FirstOrDefaultAsync(cancellationToken),

            UserRole.Employee => await context.Employees
                .Where(e => e.UserId == user.Id)
                .Select(e => (Guid?)e.Id)
                .FirstOrDefaultAsync(cancellationToken),

            _ => null
        };
    }

    private AuthResponse CreateAuthResponse(User user, Guid? actorId)
    {
        var (token, expiresAt) = tokenService.GenerateToken(user, actorId);

        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            ActorId = actorId,
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
