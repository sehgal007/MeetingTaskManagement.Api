using System;
using System.Collections.Generic;
using FluentAssertions;
using MeetingTaskManagement.Application.Commands.Meeting;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace MeetingTaskManagement.Tests.Application.Commands;

public class DeleteMeetingHandlerTests
{
    [Fact]
    public async Task Handle_ShouldSoftDeleteMeeting()
    {
        var repo = new Mock<IMeetingRepository>();
        var logger = new Mock<ILogger<DeleteMeetingHandler>>();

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

        var handler = new DeleteMeetingHandler(repo.Object, logger.Object);

        var result = await handler.Handle(new DeleteMeetingCommand(meeting.Id), CancellationToken.None);

        result.Success.Should().BeTrue();
    }
}