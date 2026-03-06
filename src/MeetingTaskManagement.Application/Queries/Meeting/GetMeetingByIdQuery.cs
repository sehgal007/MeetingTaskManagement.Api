using MediatR;
using Microsoft.Extensions.Logging;
using MeetingTaskManagement.Application.DTOs.Meeting;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Application.Mappings;

namespace MeetingTaskManagement.Application.Queries.Meeting;

/// <summary>
/// Query used to retrieve a meeting by its unique identifier.
/// Soft-deleted meetings are not returned.
/// </summary>
/// <param name="MeetingId">Unique identifier of the meeting.</param>
public record GetMeetingByIdQuery(Guid MeetingId)
    : IRequest<MeetingDto?>;

/// <summary>
/// Handles retrieval of a single meeting.
/// </summary>
public class GetMeetingByIdHandler(
    IMeetingRepository meetingRepository,
    ILogger<GetMeetingByIdHandler> logger)
    : IRequestHandler<GetMeetingByIdQuery, MeetingDto?>
{
    public async Task<MeetingDto?> Handle(
        GetMeetingByIdQuery request,
        CancellationToken cancellationToken)
    {
        var meeting = await meetingRepository.GetByIdAsync(request.MeetingId);

        // Guard clause: meeting must exist and must not be soft deleted
        if (meeting is null || meeting.IsDeleted)
        {
            logger.LogWarning(
                "Meeting retrieval failed. MeetingId: {MeetingId} not found.",
                request.MeetingId);

            return null;
        }

        logger.LogInformation(
            "Meeting retrieved successfully. MeetingId: {MeetingId}",
            request.MeetingId);

        return meeting.ToDto();
    }
}