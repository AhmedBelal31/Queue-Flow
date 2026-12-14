using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueueFlow.Common.Extensions;
using QueueFlow.Common.Responses;
using QueueFlow.Features.Services.DTOs;
using QueueFlow.Features.Services.Services;

namespace QueueFlow.Features.Services.Controllers;

/// <summary>
/// Manages services offered by providers.
/// </summary>
[Authorize]
[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
[Tags("Services")]
[Produces("application/json")]
public class ServicesController(IServicesService servicesService) : ControllerBase
{
    /// <summary>
    /// Creates a new service under the authenticated provider.
    /// </summary>
    [Authorize(Roles = "Provider")]
    [HttpPost]
    [EndpointName("CreateService")]
    [EndpointSummary("Create a new service")]
    [EndpointDescription("Creates a service offered by the authenticated provider.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<ServiceResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<IActionResult> Create(
        [FromBody] CreateServiceRequest request,
        CancellationToken cancellationToken)
    {
        var providerId = User.GetActorId();
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await servicesService.CreateAsync(providerId.Value, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Lists services offered by a specific provider.
    /// </summary>
    [HttpGet("provider/{providerId:guid}")]
    [EndpointName("GetProviderServices")]
    [EndpointSummary("List services by provider")]
    [EndpointDescription("Returns services offered by the specified provider. Customers see active services; providers can pass onlyActive=false.")]
    [ProducesResponseType<ApiResponse<List<ServiceResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ServiceResponse>>> GetByProvider(
        Guid providerId,
        [FromQuery] bool onlyActive = true,
        CancellationToken cancellationToken = default)
    {
        var result = await servicesService.GetByProviderAsync(providerId, onlyActive, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a single service by its unique identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [EndpointName("GetServiceById")]
    [EndpointSummary("Get service by ID")]
    [EndpointDescription("Returns details of a single service by GUID.")]
    [ProducesResponseType<ApiResponse<ServiceResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<ServiceResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await servicesService.GetByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Updates an existing service belonging to the authenticated provider.
    /// </summary>
    [Authorize(Roles = "Provider")]
    [HttpPut("{id:guid}")]
    [EndpointName("UpdateService")]
    [EndpointSummary("Update a service")]
    [EndpointDescription("Updates a service belonging to the authenticated provider.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<ServiceResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<ServiceResponse>> Update(
        Guid id,
        [FromBody] UpdateServiceRequest request,
        CancellationToken cancellationToken)
    {
        var providerId = User.GetActorId();
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await servicesService.UpdateAsync(providerId.Value, id, request, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Deletes a service belonging to the authenticated provider.
    /// </summary>
    [Authorize(Roles = "Provider")]
    [HttpDelete("{id:guid}")]
    [EndpointName("DeleteService")]
    [EndpointSummary("Delete a service")]
    [EndpointDescription("Deletes a service belonging to the authenticated provider.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var providerId = User.GetActorId();
        if (providerId is null)
        {
            return Forbid();
        }

        await servicesService.DeleteAsync(providerId.Value, id, cancellationToken);
        return NoContent();
    }
}
