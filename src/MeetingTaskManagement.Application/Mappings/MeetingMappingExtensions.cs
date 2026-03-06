using MeetingTaskManagement.Application.DTOs.Meeting;
using MeetingTaskManagement.Domain.Entities;
using System.Diagnostics.CodeAnalysis;

namespace MeetingTaskManagement.Application.Mappings;

/// <summary>
/// Provides mapping extensions for converting Meeting domain entities
/// into Meeting DTOs used by the API layer.
/// </summary>
[ExcludeFromCodeCoverage]
public static class MeetingMappingExtensions
{
    /// <summary>
    /// Converts a Meeting entity into a MeetingDto.
    /// </summary>
    public static MeetingDto ToDto(this Meeting meeting)
    {
        ArgumentNullException.ThrowIfNull(meeting);

        return new MeetingDto
        {
            Id = meeting.Id,
            Title = meeting.Title,
            Description = meeting.Description,
            StartTime = meeting.StartTime,
            EndTime = meeting.EndTime,
            Attendees = meeting.Attendees
        };
    }

    /// <summary>
    /// Converts a collection of Meeting entities into a list of MeetingDto objects.
    /// </summary>
    public static List<MeetingDto> ToDtoList(this IEnumerable<Meeting> meetings)
    {
        ArgumentNullException.ThrowIfNull(meetings);

        return [.. meetings.Select(m => m.ToDto())];
    }
}