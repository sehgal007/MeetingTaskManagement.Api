using MediatR;
using Microsoft.AspNetCore.Mvc;
using MeetingTaskManagement.Application.DTOs.Report;
using MeetingTaskManagement.Application.Queries.Report;
using TaskStatus = MeetingTaskManagement.Domain.Enums.TaskStatus;

namespace MeetingTaskManagement.Api.Controllers;

/// <summary>
/// Provides reporting endpoints for meetings and tasks.
/// </summary>
[ApiController]
[Route("api/v1/reports")]
public class ReportsController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Generates a meeting report for a given date range.
    /// Optional filters include attendee and task status.
    /// </summary>
    [HttpGet("meetings")]
    public async Task<ActionResult<MeetingReportDto>> GetMeetingReport(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] string? attendee,
        [FromQuery] TaskStatus? taskStatus)
    {
        var filter = new MeetingReportFilter
        {
            StartDate = startDate,
            EndDate = endDate,
            Attendee = attendee,
            TaskStatus = taskStatus
        };

        var report = await mediator.Send(new GetMeetingReportQuery(filter));

        return Ok(report);
    }
}