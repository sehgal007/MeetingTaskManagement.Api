using MediatR;
using Microsoft.Extensions.Logging;
using MeetingTaskManagement.Application.Constants;
using MeetingTaskManagement.Application.DTOs.Meeting;
using MeetingTaskManagement.Application.Interfaces;

namespace MeetingTaskManagement.Application.Commands.Meeting;

/// <summary>
/// Command used to create a new meeting.
/// </summary>
/// <param name="Title">Title of the meeting.</param>
/// <param name="Description">Description or purpose of the meeting.</param>
/// <param name="StartTime">Meeting start time.</param>
/// <param name="EndTime">Meeting end time.</param>
/// <param name="Attendees">List of meeting attendees.</param>
public record CreateMeetingCommand(
    string Title,
    string Description,
    DateTime StartTime,
    DateTime EndTime,
    List<string> Attendees
) : IRequest<CreateMeetingResponse>;


/// <summary>
/// Handles the creation of a meeting.
/// </summary>
public class CreateMeetingHandler(
    IMeetingRepository meetingRepository,
    ILogger<CreateMeetingHandler> logger)
    : IRequestHandler<CreateMeetingCommand, CreateMeetingResponse>
{
    public async Task<CreateMeetingResponse> Handle(
        CreateMeetingCommand request,
        CancellationToken cancellationToken)
    {
        var meeting = new Domain.Entities.Meeting
        {
            Title = request.Title,
            Description = request.Description,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Attendees = request.Attendees,

            CreatedOn = DateTime.UtcNow,
            CreatedBy = "system", // Placeholder until authentication is introduced
            IsDeleted = false
        };

        await meetingRepository.AddAsync(meeting);

        logger.LogInformation(
            "Meeting created successfully. MeetingId: {MeetingId}, Title: {Title}",
            meeting.Id,
            meeting.Title);

        return new CreateMeetingResponse
        {
            MeetingId = meeting.Id,
            Message = ApiMessages.MeetingCreated
        };
    }
}