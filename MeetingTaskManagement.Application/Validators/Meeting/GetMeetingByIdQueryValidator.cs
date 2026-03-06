using FluentValidation;
using MeetingTaskManagement.Application.Queries.Meeting;

namespace MeetingTaskManagement.Application.Validators.Meeting;

public class GetMeetingByIdQueryValidator : AbstractValidator<GetMeetingByIdQuery>
{
    public GetMeetingByIdQueryValidator()
    {
        RuleFor(x => x.MeetingId)
            .NotEmpty().WithMessage("MeetingId is required.");
    }
}
