using MediatR;
using Microsoft.Extensions.Logging;
using MeetingTaskManagement.Application.Constants;
using MeetingTaskManagement.Application.DTOs.Meeting;
using MeetingTaskManagement.Application.Interfaces;

namespace MeetingTaskManagement.Application.Commands.Meeting;

/// <summary>
/// Command used to update an existing meeting.
/// </summary>
/// <param name="MeetingId">Unique identifier of the meeting.</param>
/// <param name="Title">Updated meeting title.</param>
/// <param name="Description">Updated meeting description.</param>
/// <param name="StartTime">Updated meeting start time.</param>
/// <param name="EndTime">Updated meeting end time.</param>
/// <param name="Attendees">Updated list of attendees.</param>
public record UpdateMeetingCommand(
    Guid MeetingId,
    string Title,
    string Description,
    DateTime StartTime,
    DateTime EndTime,
    List<string> Attendees
) : IRequest<UpdateMeetingResponse>;


/// <summary>
/// Handles updating an existing meeting.
/// </summary>
public class UpdateMeetingHandler(
    IMeetingRepository meetingRepository,
    ILogger<UpdateMeetingHandler> logger)
    : IRequestHandler<UpdateMeetingCommand, UpdateMeetingResponse>
{
    public async Task<UpdateMeetingResponse> Handle(
        UpdateMeetingCommand request,
        CancellationToken cancellationToken)
    {
        var meeting = await meetingRepository.GetByIdAsync(request.MeetingId);

        // Guard clause: meeting must exist and must not be soft-deleted
        if (meeting is null || meeting.IsDeleted)
        {
            logger.LogWarning(
                "Meeting update failed. MeetingId: {MeetingId} not found.",
                request.MeetingId);

            return new UpdateMeetingResponse
            {
                Success = false,
                Message = ApiMessages.MeetingNotFound
            };
        }

        meeting.Title = request.Title;
        meeting.Description = request.Description;
        meeting.StartTime = request.StartTime;
        meeting.EndTime = request.EndTime;
        meeting.Attendees = request.Attendees;

        meeting.UpdatedOn = DateTime.UtcNow;
        meeting.UpdatedBy = "system"; // placeholder until authentication is added

        await meetingRepository.UpdateAsync(meeting);

        logger.LogInformation(
            "Meeting updated successfully. MeetingId: {MeetingId}",
            request.MeetingId);

        return new UpdateMeetingResponse
        {
            Success = true,
            Message = ApiMessages.MeetingUpdated
        };
    }
}