using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueueFlow.Common.Responses;
using QueueFlow.Features.Auth.DTOs;
using QueueFlow.Features.Auth.Services;

namespace QueueFlow.Features.Auth.Controllers;

/// <summary>
/// Handles user registration, login, and current-user identity inspection.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("Auth")]
[Produces("application/json")]
public class AuthController(IAuthService authService) : ControllerBase
{
    /// <summary>
    /// Registers a new customer account.
    /// </summary>
    [HttpPost("register/customer")]
    [EndpointName("RegisterCustomer")]
    [EndpointSummary("Register a customer")]
    [EndpointDescription("Creates a Customer user account and returns a signed JWT token.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<AuthResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> RegisterCustomer(
        [FromBody] RegisterCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.RegisterCustomerAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Registers a new provider account and business profile.
    /// </summary>
    [HttpPost("register/provider")]
    [EndpointName("RegisterProvider")]
    [EndpointSummary("Register a provider")]
    [EndpointDescription("Creates a Provider user account with its business profile and returns a signed JWT token.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<AuthResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> RegisterProvider(
        [FromBody] RegisterProviderRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.RegisterProviderAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Authenticates a user and returns a JWT token.
    /// </summary>
    [HttpPost("login")]
    [EndpointName("Login")]
    [EndpointSummary("Login")]
    [EndpointDescription("Verifies email and password for any role (Customer, Provider, Employee) and returns a signed JWT token.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<AuthResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Returns the authenticated user's profile from the database using the JWT token.
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    [EndpointName("GetCurrentUser")]
    [EndpointSummary("Get current user")]
    [EndpointDescription("Extracts the user ID from the JWT token and returns the user's account and profile data from the database.")]
    [ProducesResponseType<ApiResponse<CurrentUserResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<CurrentUserResponse>> Me(CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var result = await authService.GetCurrentUserAsync(userId, cancellationToken);
        return Ok(result);
    }
}
