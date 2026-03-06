using FluentAssertions;
using System.ComponentModel.DataAnnotations;
using MeetingTaskManagement.Application.Commands.Task;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Domain.Entities;
using Moq;
using Xunit;
using TaskStatus = MeetingTaskManagement.Domain.Enums.TaskStatus;
using Assert = Xunit.Assert;

namespace MeetingTaskManagement.Tests.Application.Commands;

public class CreateTaskHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateTask()
    {
        // Arrange
        var repo = new Mock<ITaskRepository>();
        var meetingRepo = new Mock<IMeetingRepository>();

        var meetingId = Guid.NewGuid();

        meetingRepo.Setup(x => x.GetByIdAsync(meetingId))
            .ReturnsAsync(new Meeting
            {
                Id = meetingId,
                Title = "Test Meeting",
                Description = "Test Description",
                StartTime = DateTime.UtcNow,
                EndTime = DateTime.UtcNow.AddHours(1),
                Attendees = new List<string>()
            });

        repo.Setup(x => x.AddAsync(It.IsAny<MeetingTask>()))
            .Callback<MeetingTask>(t => t.Id = Guid.NewGuid())
            .Returns(Task.CompletedTask);

        var handler = new CreateTaskHandler(repo.Object, meetingRepo.Object);

        var command = new CreateTaskCommand(
            meetingId,
            "Task",
            "Description",
            DateTime.UtcNow.AddDays(1),
            TaskStatus.Todo);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.TaskId.Should().NotBe(Guid.Empty);

        repo.Verify(x => x.AddAsync(It.IsAny<MeetingTask>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenMeetingDoesNotExist()
    {
        var repo = new Mock<ITaskRepository>();
        var meetingRepo = new Mock<IMeetingRepository>();

        meetingRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Meeting?)null);

        var handler = new CreateTaskHandler(repo.Object, meetingRepo.Object);

        var command = new CreateTaskCommand(
            Guid.NewGuid(),
            "Task",
            "Description",
            DateTime.UtcNow.AddDays(1),
            TaskStatus.Todo);

        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.Handle(command, CancellationToken.None));
    }
}