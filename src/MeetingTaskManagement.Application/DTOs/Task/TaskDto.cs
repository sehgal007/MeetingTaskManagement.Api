using System.Diagnostics.CodeAnalysis;
using TaskStatus = MeetingTaskManagement.Domain.Enums.TaskStatus;

namespace MeetingTaskManagement.Application.DTOs.Task;

[ExcludeFromCodeCoverage]
public class TaskDto
{
    public Guid Id { get; set; }

    public Guid MeetingId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime DueDate { get; set; }

    public TaskStatus Status { get; set; }
}