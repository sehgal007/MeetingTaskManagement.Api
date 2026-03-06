using MediatR;
using MeetingTaskManagement.Application.Commands.Meeting;
using MeetingTaskManagement.Application.Common.Pagination;
using MeetingTaskManagement.Application.DTOs.Meeting;
using MeetingTaskManagement.Application.Queries.Meeting;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

namespace MeetingTaskManagement.Api.Controllers;

/// <summary>
/// Provides endpoints to create, retrieve, update, and delete meetings.
/// </summary>
[ApiController]
[Route("api/v1/meetings")]
[ExcludeFromCodeCoverage]
public class MeetingsController(
    IMediator mediator,
    ILogger<MeetingsController> logger) : ControllerBase
{
    /// <summary>
    /// Creates a new meeting.
    /// </summary>
    /// <param name="command">Meeting details required to create the meeting.</param>
    /// <returns>The created meeting identifier and confirmation message.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(CreateMeetingResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateMeetingResponse>> CreateMeeting([FromBody] CreateMeetingCommand command)
    {
        var response = await mediator.Send(command);

        logger.LogInformation(
            "Meeting created successfully. MeetingId: {MeetingId}",
            response.MeetingId);

        return CreatedAtAction(
            nameof(GetMeetingById),
            new { id = response.MeetingId },
            response);
    }

    /// <summary>
    /// Retrieves a meeting by its unique identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(MeetingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMeetingById(Guid id)
    {
        var meeting = await mediator.Send(new GetMeetingByIdQuery(id));

        if (meeting is null)
        {
            logger.LogWarning("Meeting not found. MeetingId: {MeetingId}", id);
            return NotFound();
        }

        return Ok(meeting);
    }

    /// <summary>
    /// Retrieves a paginated list of meetings.
    /// </summary>
    /// <param name="pageNumber">
    /// Page number to retrieve. Default value is 1.
    /// </param>
    /// <param name="pageSize">
    /// Number of records per page. Default value is 10.
    /// </param>
    /// <returns>
    /// A paginated list of meetings.
    /// </returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<MeetingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<MeetingDto>>> GetAllMeetings(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        logger.LogInformation(
            "Request received to retrieve meetings. PageNumber: {PageNumber}, PageSize: {PageSize}",
            pageNumber,
            pageSize);

        var pagination = new PaginationRequest
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var meetings = await mediator.Send(new GetAllMeetingsQuery(pagination));

        return Ok(meetings);
    }

    /// <summary>
    /// Updates an existing meeting.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UpdateMeetingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateMeeting(Guid id, [FromBody] UpdateMeetingCommand command)
    {
        if (id != command.MeetingId)
        {
            logger.LogWarning(
                "Meeting update failed due to ID mismatch. RouteId: {RouteId}, CommandId: {CommandId}",
                id,
                command.MeetingId);

            return BadRequest("Route id and command MeetingId must match.");
        }

        var result = await mediator.Send(command);

        if (!result.Success)
        {
            logger.LogWarning("Meeting update failed. MeetingId: {MeetingId}", id);
            return NotFound(result);
        }

        logger.LogInformation("Meeting updated successfully. MeetingId: {MeetingId}", id);

        return Ok(result);
    }

    /// <summary>
    /// Deletes an existing meeting.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(DeleteMeetingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteMeeting(Guid id)
    {
        var result = await mediator.Send(new DeleteMeetingCommand(id));

        if (!result.Success)
        {
            logger.LogWarning("Meeting deletion failed. MeetingId: {MeetingId}", id);
            return NotFound(result);
        }

        logger.LogInformation("Meeting deleted successfully. MeetingId: {MeetingId}", id);

        return Ok(result);
    }
}