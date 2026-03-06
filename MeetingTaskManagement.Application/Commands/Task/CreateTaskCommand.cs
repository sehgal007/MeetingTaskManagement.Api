using MediatR;
using Microsoft.Extensions.Logging;
using MeetingTaskManagement.Application.Constants;
using MeetingTaskManagement.Application.DTOs.Task;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Domain.Entities;
using TaskStatus = MeetingTaskManagement.Domain.Enums.TaskStatus;
using System.ComponentModel.DataAnnotations;

namespace MeetingTaskManagement.Application.Commands.Task;

/// <summary>
/// Command used to create a new task associated with a meeting.
/// </summary>
/// <param name="MeetingId">Identifier of the meeting the task belongs to.</param>
/// <param name="Title">Task title.</param>
/// <param name="Description">Task description.</param>
/// <param name="DueDate">Task due date.</param>
/// <param name="Status">Current status of the task.</param>
public record CreateTaskCommand(
    Guid MeetingId,
    string Title,
    string Description,
    DateTime DueDate,
    TaskStatus Status
) : IRequest<CreateTaskResponse>;


public class CreateTaskHandler(
    ITaskRepository taskRepository,
    IMeetingRepository meetingRepository)
    : IRequestHandler<CreateTaskCommand, CreateTaskResponse>
{
    public async Task<CreateTaskResponse> Handle(
        CreateTaskCommand request,
        CancellationToken cancellationToken)
    {
        var meeting = await meetingRepository.GetByIdAsync(request.MeetingId);

        if (meeting is null || meeting.IsDeleted)
        {
            throw new ValidationException("Meeting does not exist.");
        }

        var task = new MeetingTask
        {
            MeetingId = request.MeetingId,
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            Status = request.Status,
            CreatedOn = DateTime.UtcNow,
            CreatedBy = "system"
        };

        await taskRepository.AddAsync(task);

        return new CreateTaskResponse
        {
            TaskId = task.Id,
            Message = ApiMessages.TaskCreated
        };
    }
}