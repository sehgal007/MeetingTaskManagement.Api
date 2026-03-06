using FluentValidation;
using MeetingTaskManagement.Application.DTOs.Report;

namespace MeetingTaskManagement.Application.Validators.Report;

/// <summary>
/// Validator for meeting report filters.
/// Ensures valid date range input.
/// </summary>
public class MeetingReportFilterValidator : AbstractValidator<MeetingReportFilter>
{
    public MeetingReportFilterValidator()
    {
        RuleFor(x => x.StartDate)
            .NotEmpty()
            .WithMessage("StartDate is required.");

        RuleFor(x => x.EndDate)
            .NotEmpty()
            .WithMessage("EndDate is required.");

        RuleFor(x => x)
            .Must(x => x.EndDate >= x.StartDate)
            .WithMessage("EndDate must be greater than or equal to StartDate.");
    }
}