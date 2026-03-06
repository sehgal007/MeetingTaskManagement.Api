using FluentValidation;
using MeetingTaskManagement.Application.Commands.Meeting;

namespace MeetingTaskManagement.Application.Validators.Meeting;

public class UpdateMeetingCommandValidator : AbstractValidator<UpdateMeetingCommand>
{
    public UpdateMeetingCommandValidator()
    {
        RuleFor(x => x.MeetingId)
            .NotEmpty().WithMessage("MeetingId is required.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.Attendees)
            .NotNull().WithMessage("Attendees list is required.")
            .Must(a => a != null && a.Count > 0).WithMessage("At least one attendee is required.");

        RuleForEach(x => x.Attendees)
            .NotEmpty().WithMessage("Attendee value must not be empty.");

        RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("StartTime is required.");

        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("EndTime is required.")
            .GreaterThan(x => x.StartTime).WithMessage("EndTime must be after StartTime.");

        RuleFor(x => x.Attendees)
            .Must(a => a == null || a.Distinct().Count() == a.Count)
            .WithMessage("Attendees must not contain duplicate values.");
    }
}
