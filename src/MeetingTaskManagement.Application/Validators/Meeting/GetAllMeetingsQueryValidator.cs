using FluentValidation;
using MeetingTaskManagement.Application.Queries.Meeting;

namespace MeetingTaskManagement.Application.Validators.Meeting;

public class GetAllMeetingsQueryValidator : AbstractValidator<GetAllMeetingsQuery>
{
    public GetAllMeetingsQueryValidator()
    {
        RuleFor(x => x.Pagination)
            .NotNull().WithMessage("Pagination is required.");

        RuleFor(x => x.Pagination.PageNumber)
            .GreaterThan(0).WithMessage("PageNumber must be greater than 0.");

        RuleFor(x => x.Pagination.PageSize)
            .GreaterThan(0).WithMessage("PageSize must be greater than 0.");
    }
}
