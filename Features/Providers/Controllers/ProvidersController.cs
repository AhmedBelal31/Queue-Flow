using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueueFlow.Common.Extensions;
using QueueFlow.Common.Responses;
using QueueFlow.Features.Providers.DTOs;
using QueueFlow.Features.Providers.Services;

namespace QueueFlow.Features.Providers.Controllers;

/// <summary>
/// Manages service providers in QueueFlow.
/// </summary>
[Authorize]
[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
[Tags("Providers")]
[Produces("application/json")]
public class ProvidersController(IProviderService providerService)
    : ControllerBase
{
    /// <summary>
    /// Creates a new service provider.
    /// </summary>
    /// <remarks>
    /// Validates the request payload and ensures the phone number is unique across all providers.
    /// </remarks>
    /// <param name="request">Provider details to create.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The newly created provider wrapped in an API response envelope.</returns>
    [Authorize(Roles = "Provider")]
    [HttpPost]
    [EndpointName("CreateProvider")]
    [EndpointSummary("Create a new provider")]
    [EndpointDescription("Registers a new service provider after validating fields and verifying phone number uniqueness.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<ProviderResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Create(
        [FromBody] CreateProviderRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await providerService.CreateAsync(
            userId.Value,
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    /// <summary>
    /// Retrieves a paginated list of service providers.
    /// </summary>
    /// <remarks>
    /// Supports filtering by active status (<c>isActive</c>), searching across name, description, phone number, and address (<c>search</c>),
    /// and sorting by <c>createdAt</c>, <c>name</c>, or <c>address</c>.
    /// </remarks>
    /// <param name="parameters">Pagination, filtering, search, and sorting options.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>A paginated list of providers.</returns>
    [HttpGet]
    [EndpointName("GetProviders")]
    [EndpointSummary("List providers")]
    [EndpointDescription("Returns a paginated list of providers with optional filtering, full-text search, and sorting.")]
    [ProducesResponseType<ApiResponse<PagedResponse<ProviderResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<ProviderResponse>>> GetAll(
        [FromQuery] ProviderQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        var result = await providerService.GetAllAsync(
            parameters,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Retrieves a single service provider by its unique identifier.
    /// </summary>
    /// <param name="id">Unique identifier (GUID) of the provider.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The matching provider details.</returns>
    [HttpGet("{id:guid}")]
    [EndpointName("GetProviderById")]
    [EndpointSummary("Get provider by ID")]
    [EndpointDescription("Fetches a single provider by its GUID. Returns 404 Not Found if no provider matches.")]
    [ProducesResponseType<ApiResponse<ProviderResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<ProviderResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var provider = await providerService.GetByIdAsync(
            id,
            cancellationToken);

        return Ok(provider);
    }

    /// <summary>
    /// Updates an existing service provider.
    /// </summary>
    /// <remarks>
    /// Replaces the provider's name, description, phone number, and address.
    /// Returns 409 Conflict if the updated phone number belongs to another provider.
    /// </remarks>
    /// <param name="id">Unique identifier (GUID) of the provider to update.</param>
    /// <param name="request">Updated provider details.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The updated provider details.</returns>
    [Authorize(Roles = "Provider")]
    [HttpPut("{id:guid}")]
    [EndpointName("UpdateProvider")]
    [EndpointSummary("Update an existing provider")]
    [EndpointDescription("Updates all editable fields of a provider by GUID after validating input and phone number uniqueness.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<ProviderResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<ProviderResponse>> Update(
        Guid id,
        [FromBody] UpdateProviderRequest request,
        CancellationToken cancellationToken)
    {
        if (User.GetActorId() != id)
        {
            return Forbid();
        }

        var provider = await providerService.UpdateAsync(
            id,
            request,
            cancellationToken);

        return Ok(provider);
    }

    /// <summary>
    /// Deletes a service provider by its unique identifier.
    /// </summary>
    /// <param name="id">Unique identifier (GUID) of the provider to delete.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>No content when deletion succeeds.</returns>
    [Authorize(Roles = "Provider")]
    [HttpDelete("{id:guid}")]
    [EndpointName("DeleteProvider")]
    [EndpointSummary("Delete a provider")]
    [EndpointDescription("Permanently removes a provider by GUID. Returns 404 Not Found if the provider does not exist.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (User.GetActorId() != id)
        {
            return Forbid();
        }

        await providerService.DeleteAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}
