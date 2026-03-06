using FluentValidation;
using MeetingTaskManagement.Application.Common.Pagination;

namespace MeetingTaskManagement.Application.Validators.Common;

public class PaginationRequestValidator : AbstractValidator<PaginationRequest>
{
    private const int MaxPageSize = 100;

    public PaginationRequestValidator()
    {
        RuleFor(x => x)
            .NotNull().WithMessage("Pagination request is required.");

        RuleFor(x => x.PageNumber)
            .GreaterThan(0).WithMessage("PageNumber must be greater than 0.");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("PageSize must be greater than 0.")
            .LessThanOrEqualTo(MaxPageSize).WithMessage($"PageSize must not exceed {MaxPageSize}.");
    }
}
