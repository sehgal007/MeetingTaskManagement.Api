using System.Diagnostics.CodeAnalysis;

namespace MeetingTaskManagement.Application.Constants;

/// <summary>
/// Centralized API response messages used across the application.
/// Keeping messages in a single location avoids magic strings
/// and ensures consistency across handlers and controllers.
/// </summary>
[ExcludeFromCodeCoverage]
public sealed class ApiMessages
{
    private ApiMessages() { } // Prevent instantiation

    // Meeting Messages
    public const string MeetingCreated = "Meeting created successfully";
    public const string MeetingUpdated = "Meeting updated successfully";
    public const string MeetingDeleted = "Meeting deleted successfully";
    public const string MeetingNotFound = "Meeting not found";

    // Task Messages
    public const string TaskCreated = "Task created successfully";
    public const string TaskUpdated = "Task updated successfully";
    public const string TaskDeleted = "Task deleted successfully";
    public const string TaskNotFound = "Task not found";
}