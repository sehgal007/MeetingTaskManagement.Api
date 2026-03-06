using FluentValidation;
using MeetingTaskManagement.Application.Commands.Task;

namespace MeetingTaskManagement.Application.Validators.Task;

public class DeleteTaskCommandValidator : AbstractValidator<DeleteTaskCommand>
{
    public DeleteTaskCommandValidator()
    {
        RuleFor(x => x.TaskId)
            .NotEmpty().WithMessage("TaskId is required.");
    }
}
