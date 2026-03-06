using FluentValidation;
using MeetingTaskManagement.Application.Commands.Task;

namespace MeetingTaskManagement.Application.Validators.Task;

public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(x => x.MeetingId)
            .NotEmpty().WithMessage("MeetingId is required.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.MinValue).WithMessage("DueDate must be provided.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status must be a valid value.");
    }
}
