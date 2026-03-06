using MediatR;
using Microsoft.Extensions.Logging;
using MeetingTaskManagement.Application.Constants;
using MeetingTaskManagement.Application.DTOs.Task;
using MeetingTaskManagement.Application.Interfaces;
using TaskStatus = MeetingTaskManagement.Domain.Enums.TaskStatus;

namespace MeetingTaskManagement.Application.Commands.Task;

/// <summary>
/// Command used to update an existing task.
/// </summary>
/// <param name="TaskId">Unique identifier of the task.</param>
/// <param name="Title">Updated task title.</param>
/// <param name="Description">Updated task description.</param>
/// <param name="DueDate">Updated task due date.</param>
/// <param name="Status">Updated task status.</param>
public record UpdateTaskCommand(
    Guid TaskId,
    string Title,
    string Description,
    DateTime DueDate,
    TaskStatus Status
) : IRequest<UpdateTaskResponse>;


/// <summary>
/// Handles updating an existing task.
/// </summary>
public class UpdateTaskHandler(
    ITaskRepository taskRepository,
    ILogger<UpdateTaskHandler> logger)
    : IRequestHandler<UpdateTaskCommand, UpdateTaskResponse>
{
    public async Task<UpdateTaskResponse> Handle(
        UpdateTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await taskRepository.GetByIdAsync(request.TaskId);

        // Guard clause: task must exist
        if (task is null)
        {
            logger.LogWarning(
                "Task update failed. TaskId: {TaskId} not found.",
                request.TaskId);

            return new UpdateTaskResponse
            {
                Success = false,
                Message = ApiMessages.TaskNotFound
            };
        }

        task.Title = request.Title;
        task.Description = request.Description;
        task.DueDate = request.DueDate;
        task.Status = request.Status;

        task.UpdatedOn = DateTime.UtcNow;
        task.UpdatedBy = "system"; // Placeholder until authentication is introduced

        await taskRepository.UpdateAsync(task);

        logger.LogInformation(
            "Task updated successfully. TaskId: {TaskId}",
            request.TaskId);

        return new UpdateTaskResponse
        {
            Success = true,
            Message = ApiMessages.TaskUpdated
        };
    }
}