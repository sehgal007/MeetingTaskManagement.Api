using System.Diagnostics.CodeAnalysis;

namespace MeetingTaskManagement.Application.DTOs.Task;

[ExcludeFromCodeCoverage]
public class CreateTaskResponse
{
    public Guid TaskId { get; set; }

    public string Message { get; set; } = string.Empty;
}