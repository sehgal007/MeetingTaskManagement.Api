using System.Diagnostics.CodeAnalysis;

namespace MeetingTaskManagement.Application.DTOs.Meeting;

[ExcludeFromCodeCoverage]
public class CreateMeetingResponse
{
    public Guid MeetingId { get; set; }

    public string Message { get; set; } = string.Empty;
}