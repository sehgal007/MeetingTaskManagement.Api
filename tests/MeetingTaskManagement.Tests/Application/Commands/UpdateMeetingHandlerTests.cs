using FluentAssertions;
using MeetingTaskManagement.Application.Commands.Meeting;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections;
using Xunit;

namespace MeetingTaskManagement.Tests.Application.Commands;

public class UpdateMeetingHandlerTests
{
    [Fact]
    public async Task Handle_ShouldUpdateMeeting()
    {
        var repo = new Mock<IMeetingRepository>();
        var logger = new Mock<ILogger<UpdateMeetingHandler>>();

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

        var handler = new UpdateMeetingHandler(repo.Object, logger.Object);

        var command = new UpdateMeetingCommand(
            meeting.Id,
            "New",
            "Desc",
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(1),
            new List<string> { "User" });

        var result = await handler.Handle(command, CancellationToken.None);

        result.Success.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFound_WhenMeetingMissing()
    {
        var repo = new Mock<IMeetingRepository>();
        var logger = new Mock<ILogger<UpdateMeetingHandler>>();

        repo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Meeting?)null);

        var handler = new UpdateMeetingHandler(repo.Object, logger.Object);

        var command = new UpdateMeetingCommand(
            Guid.NewGuid(),
            "Title",
            "",
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(1),
            new List<string> { "User" });

        var result = await handler.Handle(command, CancellationToken.None);

        result.Success.Should().BeFalse();
    }
}