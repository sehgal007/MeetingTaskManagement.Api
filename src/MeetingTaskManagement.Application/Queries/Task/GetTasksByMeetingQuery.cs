using MediatR;
using MeetingTaskManagement.Application.Common.Pagination;
using MeetingTaskManagement.Application.DTOs.Task;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Application.Mappings;
using Microsoft.Extensions.Logging;

namespace MeetingTaskManagement.Application.Queries.Task;

/// <summary>
/// Query used to retrieve paginated tasks for a specific meeting.
/// </summary>
/// <param name="MeetingId">Identifier of the meeting.</param>
/// <param name="Pagination">Pagination parameters.</param>
public record GetTasksByMeetingQuery(
    Guid MeetingId,
    PaginationRequest Pagination
) : IRequest<PagedResult<TaskDto>>;

/// <summary>
/// Handles retrieval of tasks associated with a meeting with pagination.
/// </summary>
public class GetTasksByMeetingHandler(
    ITaskRepository taskRepository,
    ILogger<GetTasksByMeetingHandler> logger)
    : IRequestHandler<GetTasksByMeetingQuery, PagedResult<TaskDto>>
{
    public async Task<PagedResult<TaskDto>> Handle(
        GetTasksByMeetingQuery request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Retrieving tasks for meeting {MeetingId}. PageNumber: {PageNumber}, PageSize: {PageSize}",
            request.MeetingId,
            request.Pagination.PageNumber,
            request.Pagination.PageSize);

        var tasks = await taskRepository.GetByMeetingIdAsync(request.MeetingId);

        var totalCount = tasks.Count;

        var pagedTasks = tasks
            .Skip((request.Pagination.PageNumber - 1) * request.Pagination.PageSize)
            .Take(request.Pagination.PageSize)
            .ToDtoList();

        return new PagedResult<TaskDto>
        {
            Items = pagedTasks,
            PageNumber = request.Pagination.PageNumber,
            PageSize = request.Pagination.PageSize,
            TotalCount = totalCount
        };
    }
}