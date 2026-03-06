using System.Collections.Concurrent;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Domain.Entities;

namespace MeetingTaskManagement.Infrastructure.Repositories;

/// <summary>
/// In-memory repository implementation for managing meeting tasks.
/// This implementation is used for simplicity in the assignment and
/// can be replaced with a database-backed repository in the future.
/// </summary>
public class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, MeetingTask> _tasks = new();

    /// <summary>
    /// Adds a new task to the in-memory store.
    /// </summary>
    public Task AddAsync(MeetingTask task)
    {
        task.Id = Guid.NewGuid();
        _tasks[task.Id] = task;

        return Task.CompletedTask;
    }

    /// <summary>
    /// Retrieves a task by its identifier.
    /// </summary>
    public Task<MeetingTask?> GetByIdAsync(Guid id)
    {
        _tasks.TryGetValue(id, out var task);
        return Task.FromResult(task);
    }

    /// <summary>
    /// Retrieves all tasks associated with a specific meeting.
    /// </summary>
    public Task<IReadOnlyList<MeetingTask>> GetByMeetingIdAsync(Guid meetingId)
    {
        var tasks = _tasks.Values
            .Where(t => t.MeetingId == meetingId)
            .ToList();

        return Task.FromResult<IReadOnlyList<MeetingTask>>(tasks);
    }

    /// <summary>
    /// Retrieves all tasks in the system.
    /// </summary>
    public Task<IReadOnlyList<MeetingTask>> GetAllAsync()
    {
        return Task.FromResult<IReadOnlyList<MeetingTask>>(
            [.. _tasks.Values]);
    }

    /// <summary>
    /// Updates an existing task in the store.
    /// </summary>
    public Task UpdateAsync(MeetingTask task)
    {
        _tasks[task.Id] = task;
        return Task.CompletedTask;
    }

    /// <summary>
    /// Permanently deletes a task from the store.
    /// </summary>
    public Task DeleteAsync(Guid id)
    {
        _tasks.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}