namespace QueueFlow.Features.Employees.DTOs;

public class UpdateEmployeeRequest
{
    public string FullName { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
