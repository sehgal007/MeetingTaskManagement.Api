using System.Diagnostics.CodeAnalysis;
using TaskStatus = MeetingTaskManagement.Domain.Enums.TaskStatus;

namespace MeetingTaskManagement.Application.DTOs.Report;

[ExcludeFromCodeCoverage]
public class MeetingReportFilter
{
    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string? Attendee { get; set; }

    public TaskStatus? TaskStatus { get; set; }
}