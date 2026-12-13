using QueueFlow.Features.Employees.DTOs;

namespace QueueFlow.Features.Employees.Services;

public interface IEmployeeService
{
    Task<EmployeeResponse> CreateAsync(
        Guid providerId,
        CreateEmployeeRequest request,
        CancellationToken cancellationToken = default);

    Task<List<EmployeeResponse>> GetAllByProviderAsync(
        Guid providerId,
        CancellationToken cancellationToken = default);

    Task<EmployeeResponse> GetByIdAsync(
        Guid providerId,
        Guid employeeId,
        CancellationToken cancellationToken = default);

    Task<EmployeeResponse> UpdateAsync(
        Guid providerId,
        Guid employeeId,
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid providerId,
        Guid employeeId,
        CancellationToken cancellationToken = default);
}
