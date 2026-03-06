using System.Collections.Concurrent;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Domain.Entities;

namespace MeetingTaskManagement.Infrastructure.Repositories;

/// <summary>
/// In-memory repository implementation for storing meetings.
/// Used for simplicity in the current assignment.
/// </summary>
public class InMemoryMeetingRepository : IMeetingRepository
{
    private readonly ConcurrentDictionary<Guid, Meeting> _meetings = new();

    /// <summary>
    /// Adds a new meeting to the in-memory store.
    /// </summary>
    public Task AddAsync(Meeting meeting)
    {
        meeting.Id = Guid.NewGuid();
        _meetings[meeting.Id] = meeting;

        return Task.CompletedTask;
    }

    /// <summary>
    /// Retrieves a meeting by its identifier.
    /// </summary>
    public Task<Meeting?> GetByIdAsync(Guid id)
    {
        _meetings.TryGetValue(id, out var meeting);
        return Task.FromResult(meeting);
    }

    /// <summary>
    /// Retrieves all meetings from the in-memory store.
    /// Soft-deleted meetings may still exist and should be filtered by the caller.
    /// </summary>
    public Task<IReadOnlyList<Meeting>> GetAllAsync()
    {
        IReadOnlyList<Meeting> result = _meetings.Values.ToList();
        return Task.FromResult(result);
    }

    /// <summary>
    /// Updates an existing meeting in the store.
    /// </summary>
    public Task UpdateAsync(Meeting meeting)
    {
        _meetings[meeting.Id] = meeting;
        return Task.CompletedTask;
    }
}