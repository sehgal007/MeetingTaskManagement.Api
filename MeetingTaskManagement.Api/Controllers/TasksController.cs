using MediatR;
using MeetingTaskManagement.Application.Commands.Task;
using MeetingTaskManagement.Application.Common.Pagination;
using MeetingTaskManagement.Application.DTOs.Task;
using MeetingTaskManagement.Application.Queries.Task;
using Microsoft.AspNetCore.Mvc;

namespace MeetingTaskManagement.Api.Controllers;

/// <summary>
/// Provides endpoints to manage tasks associated with meetings.
/// </summary>
[ApiController]
[Route("api/v1/tasks")]
public class TasksController(
    IMediator mediator,
    ILogger<TasksController> logger) : ControllerBase
{
    /// <summary>
    /// Creates a new task for a meeting.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CreateTaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateTaskResponse>> Create([FromBody] CreateTaskCommand command)
    {
        var result = await mediator.Send(command);

        logger.LogInformation(
            "Task created successfully. TaskId: {TaskId}, MeetingId: {MeetingId}",
            result.TaskId,
            command.MeetingId);

        return Created(
            $"api/v1/tasks/{result.TaskId}",
            result);
    }

    /// <summary>
    /// Retrieves paginated tasks associated with a specific meeting.
    /// </summary>
    /// <param name="meetingId">Identifier of the meeting.</param>
    /// <param name="pageNumber">Page number to retrieve. Default is 1.</param>
    /// <param name="pageSize">Number of records per page. Default is 10.</param>
    /// <returns>A paginated list of tasks.</returns>
    [HttpGet("meeting/{meetingId}")]
    [ProducesResponseType(typeof(PagedResult<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<TaskDto>>> GetTasksByMeeting(
        Guid meetingId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        logger.LogInformation(
            "Request received to retrieve tasks for meeting {MeetingId}. PageNumber: {PageNumber}, PageSize: {PageSize}",
            meetingId,
            pageNumber,
            pageSize);

        var pagination = new PaginationRequest
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var result = await mediator.Send(
            new GetTasksByMeetingQuery(meetingId, pagination));

        return Ok(result);
    }

    /// <summary>
    /// Updates an existing task.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UpdateTaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskCommand command)
    {
        if (id != command.TaskId)
        {
            logger.LogWarning(
                "Task update failed due to ID mismatch. RouteId: {RouteId}, CommandId: {CommandId}",
                id,
                command.TaskId);

            return BadRequest("Route id and command TaskId must match.");
        }

        var result = await mediator.Send(command);

        if (!result.Success)
        {
            logger.LogWarning("Task update failed. TaskId: {TaskId}", id);
            return NotFound(result);
        }

        logger.LogInformation("Task updated successfully. TaskId: {TaskId}", id);

        return Ok(result);
    }

    /// <summary>
    /// Deletes an existing task.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(DeleteTaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await mediator.Send(new DeleteTaskCommand(id));

        if (!result.Success)
        {
            logger.LogWarning("Task deletion failed. TaskId: {TaskId}", id);
            return NotFound(result);
        }

        logger.LogInformation("Task deleted successfully. TaskId: {TaskId}", id);

        return Ok(result);
    }
}