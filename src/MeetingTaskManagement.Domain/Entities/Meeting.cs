namespace MeetingTaskManagement.Domain.Entities;

/// <summary>
/// Represents a meeting scheduled within the system.
/// </summary>
public class Meeting : AuditableEntity
{
    /// <summary>
    /// Title of the meeting.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// Description or agenda of the meeting.
    /// </summary>
    public required string Description { get; set; }

    /// <summary>
    /// Start time of the meeting.
    /// </summary>
    public required DateTime StartTime { get; set; }

    /// <summary>
    /// End time of the meeting.
    /// </summary>
    public required DateTime EndTime { get; set; }

    /// <summary>
    /// List of attendees participating in the meeting.
    /// </summary>
    public required List<string> Attendees { get; set; }
}