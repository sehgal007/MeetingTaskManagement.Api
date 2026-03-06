using MediatR;
using Microsoft.Extensions.Logging;
using MeetingTaskManagement.Application.Constants;
using MeetingTaskManagement.Application.DTOs.Meeting;
using MeetingTaskManagement.Application.Interfaces;

namespace MeetingTaskManagement.Application.Commands.Meeting;

/// <summary>
/// Command used to delete a meeting.
/// Instead of removing the meeting permanently, a soft delete is performed.
/// </summary>
/// <param name="MeetingId">Unique identifier of the meeting to delete.</param>
public record DeleteMeetingCommand(Guid MeetingId)
    : IRequest<DeleteMeetingResponse>;


/// <summary>
/// Handles the deletion of a meeting.
/// Implements soft delete by marking the meeting as deleted.
/// </summary>
public class DeleteMeetingHandler(
    IMeetingRepository meetingRepository,
    ILogger<DeleteMeetingHandler> logger)
    : IRequestHandler<DeleteMeetingCommand, DeleteMeetingResponse>
{
    public async Task<DeleteMeetingResponse> Handle(
        DeleteMeetingCommand request,
        CancellationToken cancellationToken)
    {
        var meeting = await meetingRepository.GetByIdAsync(request.MeetingId);

        // Guard clause: meeting must exist and must not already be deleted
        if (meeting is null || meeting.IsDeleted)
        {
            logger.LogWarning(
                "Meeting deletion failed. MeetingId: {MeetingId} not found or already deleted.",
                request.MeetingId);

            return new DeleteMeetingResponse
            {
                Success = false,
                Message = ApiMessages.MeetingNotFound
            };
        }

        // Soft delete
        meeting.IsDeleted = true;
        meeting.UpdatedOn = DateTime.UtcNow;
        meeting.UpdatedBy = "system";

        await meetingRepository.UpdateAsync(meeting);

        logger.LogInformation(
            "Meeting deleted successfully (soft delete). MeetingId: {MeetingId}",
            request.MeetingId);

        return new DeleteMeetingResponse
        {
            Success = true,
            Message = ApiMessages.MeetingDeleted
        };
    }
}