using MeetingTaskManagement.Domain.Entities;

namespace MeetingTaskManagement.Application.Interfaces;

/// <summary>
/// Repository abstraction responsible for managing task persistence.
/// Tasks are associated with meetings and stored in an in-memory data store.
/// </summary>
public interface ITaskRepository
{
    /// <summary>
    /// Adds a new task to the data store.
    /// </summary>
    Task AddAsync(MeetingTask task);

    /// <summary>
    /// Retrieves a task by its unique identifier.
    /// Returns null if the task does not exist.
    /// </summary>
    Task<MeetingTask?> GetByIdAsync(Guid id);

    /// <summary>
    /// Retrieves all tasks associated with a specific meeting.
    /// </summary>
    Task<IReadOnlyList<MeetingTask>> GetByMeetingIdAsync(Guid meetingId);

    /// <summary>
    /// Retrieves all tasks in the system.
    /// </summary>
    Task<IReadOnlyList<MeetingTask>> GetAllAsync();

    /// <summary>
    /// Updates an existing task.
    /// </summary>
    Task UpdateAsync(MeetingTask task);

    /// <summary>
    /// Permanently deletes a task from the data store.
    /// </summary>
    Task DeleteAsync(Guid id);
}