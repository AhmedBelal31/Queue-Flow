namespace QueueFlow.Features.Employees.DTOs;

public class CreateEmployeeRequest
{
    public string FullName { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
