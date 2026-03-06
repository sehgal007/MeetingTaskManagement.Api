using System.Diagnostics.CodeAnalysis;

namespace MeetingTaskManagement.Application.DTOs.Report;

[ExcludeFromCodeCoverage]
public class MeetingReportDto
{
    public List<MeetingReportItemDto> Meetings { get; set; } = new();
}