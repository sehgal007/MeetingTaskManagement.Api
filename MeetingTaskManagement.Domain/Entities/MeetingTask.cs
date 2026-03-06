using TaskStatus = MeetingTaskManagement.Domain.Enums.TaskStatus;

namespace MeetingTaskManagement.Domain.Entities;

/// <summary>
/// Represents a task associated with a meeting.
/// Tasks track actionable items that need to be completed
/// as part of a meeting's outcome.
/// </summary>
public class MeetingTask : AuditableEntity
{
    /// <summary>
    /// Identifier of the meeting this task belongs to.
    /// </summary>
    public Guid MeetingId { get; set; }

    /// <summary>
    /// Title of the task.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Description providing additional details about the task.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Due date by which the task should be completed.
    /// </summary>
    public DateTime DueDate { get; set; }

    /// <summary>
    /// Current status of the task.
    /// </summary>
    public TaskStatus Status { get; set; }
}