namespace QueueFlow.Features.Providers.Controllers;

using Microsoft.AspNetCore.Mvc;
using QueueFlow.Features.Providers.DTOs;
using QueueFlow.Features.Providers.Services;
using System.Collections.Generic;

[ApiController]
[Route("api/[controller]")]
public class ProvidersController(IProviderService providerService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProviderResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var providers = await providerService.GetAllAsync(
            cancellationToken);

        return Ok(providers);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProviderResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var provider = await providerService.GetByIdAsync(
            id,
            cancellationToken);

        if (provider is null)
            return NotFound();

        return Ok(provider);
    }


    [HttpPost]
    public async Task<ActionResult<ProviderResponse>> Create(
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

        if (provider is null)
            return NotFound();

        return Ok(provider);
    }
    
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await providerService.DeleteAsync(
            id,
            cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}