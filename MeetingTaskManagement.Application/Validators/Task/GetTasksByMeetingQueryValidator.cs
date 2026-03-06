using FluentValidation;
using MeetingTaskManagement.Application.Queries.Task;

namespace MeetingTaskManagement.Application.Validators.Task;

public class GetTasksByMeetingQueryValidator : AbstractValidator<GetTasksByMeetingQuery>
{
    public GetTasksByMeetingQueryValidator()
    {
        RuleFor(x => x.MeetingId)
            .NotEmpty().WithMessage("MeetingId is required.");
        
        RuleFor(x => x.Pagination)
            .NotNull().WithMessage("Pagination is required.");

        RuleFor(x => x.Pagination.PageNumber)
            .GreaterThan(0).WithMessage("PageNumber must be greater than 0.");

        RuleFor(x => x.Pagination.PageSize)
            .GreaterThan(0).WithMessage("PageSize must be greater than 0.");
    }
}
