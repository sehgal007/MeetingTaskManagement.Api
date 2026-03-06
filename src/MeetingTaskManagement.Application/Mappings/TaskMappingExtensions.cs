using MeetingTaskManagement.Application.DTOs.Task;
using MeetingTaskManagement.Domain.Entities;
using System.Diagnostics.CodeAnalysis;

namespace MeetingTaskManagement.Application.Mappings;

/// <summary>
/// Provides mapping extensions for converting MeetingTask domain entities
/// into TaskDto objects used by the API layer.
/// </summary>
[ExcludeFromCodeCoverage]
public static class TaskMappingExtensions
{
    /// <summary>
    /// Converts a MeetingTask entity into a TaskDto.
    /// </summary>
    public static TaskDto ToDto(this MeetingTask task)
    {
        ArgumentNullException.ThrowIfNull(task);

        return new TaskDto
        {
            Id = task.Id,
            MeetingId = task.MeetingId,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Status = task.Status
        };
    }

    /// <summary>
    /// Converts a collection of MeetingTask entities into a list of TaskDto objects.
    /// </summary>
    public static List<TaskDto> ToDtoList(this IEnumerable<MeetingTask> tasks)
    {
        ArgumentNullException.ThrowIfNull(tasks);

        return [.. tasks.Select(t => t.ToDto())];
    }
}