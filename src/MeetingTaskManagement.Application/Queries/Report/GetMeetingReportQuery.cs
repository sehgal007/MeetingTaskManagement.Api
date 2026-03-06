using MediatR;
using MeetingTaskManagement.Application.DTOs.Report;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Application.Mappings;
using MeetingTaskManagement.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace MeetingTaskManagement.Application.Queries.Report;

/// <summary>
/// Query used to generate a meeting report.
/// </summary>
/// <param name="Filter">Filtering criteria for the report.</param>
public record GetMeetingReportQuery(MeetingReportFilter Filter)
    : IRequest<MeetingReportDto>;

/// <summary>
/// Handles generation of meeting reports within a specified date range.
/// Optional filters can be applied for attendee and task status.
/// </summary>
public class GetMeetingReportHandler(
    IMeetingRepository meetingRepository,
    ITaskRepository taskRepository,
    ILogger<GetMeetingReportHandler> logger)
    : IRequestHandler<GetMeetingReportQuery, MeetingReportDto>
{
    public async Task<MeetingReportDto> Handle(
        GetMeetingReportQuery request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Generating meeting report from {StartDate} to {EndDate}",
            request.Filter.StartDate,
            request.Filter.EndDate);

        var meetings = await meetingRepository.GetAllAsync();
        var tasks = await taskRepository.GetAllAsync();

        var filteredMeetings = meetings
            .Where(m => !m.IsDeleted)
            .Where(m => m.StartTime <= request.Filter.EndDate &&
                        m.EndTime >= request.Filter.StartDate);

        if (!string.IsNullOrWhiteSpace(request.Filter.Attendee))
        {
            filteredMeetings = filteredMeetings
                .Where(m => m.Attendees.Contains(request.Filter.Attendee));
        }

        // Group tasks once
        var tasksByMeeting = tasks
            .GroupBy(t => t.MeetingId)
            .ToDictionary(g => g.Key, g => g.AsEnumerable());

        var reportItems = new List<MeetingReportItemDto>();

        foreach (var meeting in filteredMeetings)
        {
            var meetingTasks = tasksByMeeting
                .GetValueOrDefault(meeting.Id, Enumerable.Empty<MeetingTask>());

            if (request.Filter.TaskStatus.HasValue)
            {
                meetingTasks = meetingTasks
                    .Where(t => t.Status == request.Filter.TaskStatus.Value);
            }

            reportItems.Add(new MeetingReportItemDto
            {
                MeetingId = meeting.Id,
                Title = meeting.Title,
                StartTime = meeting.StartTime,
                EndTime = meeting.EndTime,
                Attendees = meeting.Attendees,
                Tasks = meetingTasks.ToDtoList()
            });
        }

        logger.LogInformation(
            "Meeting report generated. Meetings returned: {Count}",
            reportItems.Count);

        return new MeetingReportDto
        {
            Meetings = reportItems
        };
    }
}