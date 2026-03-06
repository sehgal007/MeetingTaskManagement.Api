using FluentAssertions;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Application.Queries.Meeting;
using MeetingTaskManagement.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace MeetingTaskManagement.Tests.Application.Queries;

public class GetMeetingByIdHandlerTests
{
    [Fact]
    public async Task ShouldReturnMeeting()
    {
        var repo = new Mock<IMeetingRepository>();
        var logger = new Mock<ILogger<GetMeetingByIdHandler>>();

        var start = DateTime.UtcNow;
        var meeting = new Meeting
        {
            Id = Guid.NewGuid(),
            Title = "Test Meeting",
            Description = "Test description",
            StartTime = start,
            EndTime = start.AddHours(1),
            Attendees = new List<string>()
        };

        repo.Setup(x => x.GetByIdAsync(meeting.Id))
            .ReturnsAsync(meeting);

        var handler = new GetMeetingByIdHandler(repo.Object, logger.Object);

        var result = await handler.Handle(new GetMeetingByIdQuery(meeting.Id), CancellationToken.None);

        result.Should().NotBeNull();
    }
}