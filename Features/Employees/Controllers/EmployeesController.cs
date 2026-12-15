using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueueFlow.Common.Extensions;
using QueueFlow.Common.Responses;
using QueueFlow.Features.Employees.DTOs;
using QueueFlow.Features.Employees.Services;

namespace QueueFlow.Features.Employees.Controllers;

/// <summary>
/// Manages employees belonging to the authenticated provider.
/// </summary>
[Authorize(Roles = "Provider")]
[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
[Tags("Employees")]
[Produces("application/json")]
public class EmployeesController(IEmployeeService employeeService) : ControllerBase
{
    /// <summary>
    /// Creates a new employee and login account under the authenticated provider.
    /// </summary>
    [HttpPost]
    [EndpointName("CreateEmployee")]
    [EndpointSummary("Create a new employee")]
    [EndpointDescription("Creates an employee under the authenticated provider along with an Employee user account for login.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<EmployeeResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Create(
        [FromBody] CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var providerId = User.GetActorId();
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await employeeService.CreateAsync(providerId.Value, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Lists all active employees for a specific provider (for customer appointment booking).
    /// </summary>
    [AllowAnonymous]
    [HttpGet("provider/{providerId:guid}")]
    [EndpointName("GetEmployeesByProvider")]
    [EndpointSummary("List employees by provider")]
    [ProducesResponseType<ApiResponse<List<EmployeeResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EmployeeResponse>>> GetByProvider(
        Guid providerId,
        CancellationToken cancellationToken)
    {
        var result = await employeeService.GetAllByProviderAsync(providerId, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lists all employees belonging to the authenticated provider.
    /// </summary>
    [HttpGet]
    [EndpointName("GetEmployees")]
    [EndpointSummary("List provider employees")]
    [EndpointDescription("Returns all employees belonging to the authenticated provider.")]
    [ProducesResponseType<ApiResponse<List<EmployeeResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EmployeeResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var providerId = User.GetActorId();
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await employeeService.GetAllByProviderAsync(providerId.Value, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a specific employee belonging to the authenticated provider.
    /// </summary>
    [HttpGet("{id:guid}")]
    [EndpointName("GetEmployeeById")]
    [EndpointSummary("Get employee by ID")]
    [EndpointDescription("Returns a single employee by ID if it belongs to the authenticated provider.")]
    [ProducesResponseType<ApiResponse<EmployeeResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<EmployeeResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var providerId = User.GetActorId();
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await employeeService.GetByIdAsync(providerId.Value, id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Updates an employee belonging to the authenticated provider.
    /// </summary>
    [HttpPut("{id:guid}")]
    [EndpointName("UpdateEmployee")]
    [EndpointSummary("Update an employee")]
    [EndpointDescription("Updates an employee's details and active status. Deactivating also disables the employee's login.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<EmployeeResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<EmployeeResponse>> Update(
        Guid id,
        [FromBody] UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var providerId = User.GetActorId();
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await employeeService.UpdateAsync(providerId.Value, id, request, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Deletes an employee belonging to the authenticated provider.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [EndpointName("DeleteEmployee")]
    [EndpointSummary("Delete an employee")]
    [EndpointDescription("Removes an employee and their associated user account from the authenticated provider.")]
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

        await employeeService.DeleteAsync(providerId.Value, id, cancellationToken);
        return NoContent();
    }
}
