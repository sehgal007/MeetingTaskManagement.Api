namespace MeetingTaskManagement.Domain.Enums;

/// <summary>
/// Represents the current status of a task associated with a meeting.
/// </summary>
public enum TaskStatus
{
    /// <summary>
    /// Task has not been started yet.
    /// </summary>
    Todo,

    /// <summary>
    /// Task is currently in progress.
    /// </summary>
    InProgress,

    /// <summary>
    /// Task has been completed.
    /// </summary>
    Done
}