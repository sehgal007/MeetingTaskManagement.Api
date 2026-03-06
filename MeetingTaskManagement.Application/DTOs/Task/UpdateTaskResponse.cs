using System.Diagnostics.CodeAnalysis;

namespace MeetingTaskManagement.Application.DTOs.Task;

[ExcludeFromCodeCoverage]
public class UpdateTaskResponse
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;
}