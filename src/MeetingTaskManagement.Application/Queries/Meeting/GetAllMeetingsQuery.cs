using MediatR;
using MeetingTaskManagement.Application.Common.Pagination;
using MeetingTaskManagement.Application.DTOs.Meeting;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Application.Mappings;
using Microsoft.Extensions.Logging;

namespace MeetingTaskManagement.Application.Queries.Meeting;

/// <summary>
/// Query used to retrieve paginated meetings.
/// </summary>
public record GetAllMeetingsQuery(PaginationRequest Pagination)
    : IRequest<PagedResult<MeetingDto>>;


/// <summary>
/// Handles retrieval of meetings with pagination.
/// </summary>
public class GetAllMeetingsHandler(
    IMeetingRepository meetingRepository,
    ILogger<GetAllMeetingsHandler> logger)
    : IRequestHandler<GetAllMeetingsQuery, PagedResult<MeetingDto>>
{
    public async Task<PagedResult<MeetingDto>> Handle(
        GetAllMeetingsQuery request,
        CancellationToken cancellationToken)
    {
        var meetings = await meetingRepository.GetAllAsync();

        var filtered = meetings
            .Where(m => !m.IsDeleted)
            .ToList();

        var totalCount = filtered.Count;

        var paged = filtered
            .Skip((request.Pagination.PageNumber - 1) * request.Pagination.PageSize)
            .Take(request.Pagination.PageSize)
            .ToDtoList();

        logger.LogInformation(
            "Retrieved paginated meetings. Page: {PageNumber}, Size: {PageSize}",
            request.Pagination.PageNumber,
            request.Pagination.PageSize);

        return new PagedResult<MeetingDto>
        {
            Items = paged,
            PageNumber = request.Pagination.PageNumber,
            PageSize = request.Pagination.PageSize,
            TotalCount = totalCount
        };
    }
}