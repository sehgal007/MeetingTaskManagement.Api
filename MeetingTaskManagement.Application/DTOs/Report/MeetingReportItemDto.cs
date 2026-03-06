using MeetingTaskManagement.Application.DTOs.Task;
using System.Diagnostics.CodeAnalysis;

namespace MeetingTaskManagement.Application.DTOs.Report;

[ExcludeFromCodeCoverage]
public class MeetingReportItemDto
{
    public Guid MeetingId { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public List<string> Attendees { get; set; } = new();

    public List<TaskDto> Tasks { get; set; } = new();
}