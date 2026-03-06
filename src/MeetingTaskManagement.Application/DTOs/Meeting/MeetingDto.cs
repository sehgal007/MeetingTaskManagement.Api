using System.Diagnostics.CodeAnalysis;

namespace MeetingTaskManagement.Application.DTOs.Meeting;

[ExcludeFromCodeCoverage]
public class MeetingDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public List<string> Attendees { get; set; } = [];
}