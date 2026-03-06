using System.Diagnostics.CodeAnalysis;

namespace MeetingTaskManagement.Application.DTOs.Meeting;

[ExcludeFromCodeCoverage]
public class DeleteMeetingResponse
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;
}