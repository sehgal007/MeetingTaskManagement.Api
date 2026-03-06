using FluentValidation;
using MeetingTaskManagement.Application.Commands.Meeting;

namespace MeetingTaskManagement.Application.Validators.Meeting;

public class DeleteMeetingCommandValidator : AbstractValidator<DeleteMeetingCommand>
{
    public DeleteMeetingCommandValidator()
    {
        RuleFor(x => x.MeetingId)
            .NotEmpty().WithMessage("MeetingId is required.");
    }
}
