using FluentAssertions;
using MeetingTaskManagement.Application.Commands.Meeting;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace MeetingTaskManagement.Tests.Application.Commands;

public class CreateMeetingHandlerTests
{
    private readonly Mock<IMeetingRepository> _repo = new();
    private readonly Mock<ILogger<CreateMeetingHandler>> _logger = new();

    [Fact]
    public async Task Handle_ShouldCreateMeeting()
    {
        var handler = new CreateMeetingHandler(_repo.Object, _logger.Object);

        _repo.Setup(x => x.AddAsync(It.IsAny<Meeting>()))
            .Callback<Meeting>(m => m.Id = Guid.NewGuid())
            .Returns(Task.CompletedTask);

        var command = new CreateMeetingCommand(
            "Sprint",
            "Planning",
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(1),
            new List<string> { "Ankit" });

        var result = await handler.Handle(command, CancellationToken.None);

        result.MeetingId.Should().NotBe(Guid.Empty);

        _repo.Verify(x => x.AddAsync(It.IsAny<Meeting>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldAllowEmptyDescription()
    {
        var handler = new CreateMeetingHandler(_repo.Object, _logger.Object);

        var command = new CreateMeetingCommand(
            "Standup",
            "",
            DateTime.UtcNow,
            DateTime.UtcNow.AddMinutes(15),
            new List<string> { "User" });

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
    }
}