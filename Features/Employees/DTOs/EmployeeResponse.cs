namespace QueueFlow.Features.Employees.DTOs;

public class EmployeeResponse
{
    public Guid Id { get; set; }

    public Guid ProviderId { get; set; }

    public Guid? UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public string? Email { get; set; }

    public bool IsActive { get; set; }
}
