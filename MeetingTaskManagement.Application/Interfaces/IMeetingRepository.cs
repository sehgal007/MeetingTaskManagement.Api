using MeetingTaskManagement.Domain.Entities;

namespace MeetingTaskManagement.Application.Interfaces;

/// <summary>
/// Repository abstraction responsible for managing meeting persistence.
/// This repository uses an in-memory store in this implementation,
/// but the abstraction allows replacing it with a database implementation later.
/// </summary>
public interface IMeetingRepository
{
    /// <summary>
    /// Adds a new meeting to the data store.
    /// </summary>
    Task AddAsync(Meeting meeting);

    /// <summary>
    /// Retrieves a meeting by its unique identifier.
    /// Returns null if the meeting does not exist.
    /// </summary>
    Task<Meeting?> GetByIdAsync(Guid id);

    /// <summary>
    /// Retrieves all meetings from the data store.
    /// Soft-deleted meetings may still exist and should be filtered at the query level.
    /// </summary>
    Task<IReadOnlyList<Meeting>> GetAllAsync();

    /// <summary>
    /// Updates an existing meeting in the data store.
    /// </summary>
    Task UpdateAsync(Meeting meeting);
}