
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using QueueFlow.Common.Exceptions;
using QueueFlow.Features.Providers.DTOs;
using QueueFlow.Features.Providers.Services;

namespace QueueFlow.Features.Providers.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProvidersController(IProviderService providerService , IValidator<CreateProviderRequest> createValidator)
    : ControllerBase
{
    
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateProviderRequest request,
        CancellationToken cancellationToken)
    {
        var result = await providerService.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<ProviderResponse>>> GetAll(
        [FromQuery] ProviderQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        var result = await providerService.GetAllAsync(
            parameters,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProviderResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var provider = await providerService.GetByIdAsync(
            id,
            cancellationToken);

        return Ok(provider);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProviderResponse>> Update(
        Guid id,
        UpdateProviderRequest request,
        CancellationToken cancellationToken)
    {
        var provider = await providerService.UpdateAsync(
            id,
            request,
            cancellationToken);

        return Ok(provider);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await providerService.DeleteAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}
