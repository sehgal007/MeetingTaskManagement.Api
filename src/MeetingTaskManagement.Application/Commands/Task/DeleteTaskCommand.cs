using MediatR;
using Microsoft.Extensions.Logging;
using MeetingTaskManagement.Application.Constants;
using MeetingTaskManagement.Application.DTOs.Task;
using MeetingTaskManagement.Application.Interfaces;

namespace MeetingTaskManagement.Application.Commands.Task;

/// <summary>
/// Command used to delete a task.
/// </summary>
/// <param name="TaskId">Unique identifier of the task to delete.</param>
public record DeleteTaskCommand(Guid TaskId)
    : IRequest<DeleteTaskResponse>;


/// <summary>
/// Handles deletion of a task.
/// </summary>
public class DeleteTaskHandler(
    ITaskRepository taskRepository,
    ILogger<DeleteTaskHandler> logger)
    : IRequestHandler<DeleteTaskCommand, DeleteTaskResponse>
{
    public async Task<DeleteTaskResponse> Handle(
        DeleteTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await taskRepository.GetByIdAsync(request.TaskId);

        // Guard clause: task must exist
        if (task is null)
        {
            logger.LogWarning(
                "Task deletion failed. TaskId: {TaskId} not found.",
                request.TaskId);

            return new DeleteTaskResponse
            {
                Success = false,
                Message = ApiMessages.TaskNotFound
            };
        }

        await taskRepository.DeleteAsync(request.TaskId);

        logger.LogInformation(
            "Task deleted successfully. TaskId: {TaskId}",
            request.TaskId);

        return new DeleteTaskResponse
        {
            Success = true,
            Message = ApiMessages.TaskDeleted
        };
    }
}