using FluentAssertions;
using MeetingTaskManagement.Application.Commands.Task;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Domain.Entities;
using MeetingTaskManagement.Domain.Enums;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using TaskStatus = MeetingTaskManagement.Domain.Enums.TaskStatus;

namespace MeetingTaskManagement.Tests.Application.Commands
{
    public class UpdateTaskHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldUpdateTask()
        {
            var repo = new Mock<ITaskRepository>();
            var logger = new Mock<ILogger<UpdateTaskHandler>>();

            var task = new MeetingTask { Id = Guid.NewGuid() };

            repo.Setup(x => x.GetByIdAsync(task.Id))
                .ReturnsAsync(task);

            var handler = new UpdateTaskHandler(repo.Object, logger.Object);

            var command = new UpdateTaskCommand(
                task.Id,
                "Title",
                "Desc",
                DateTime.UtcNow,
                TaskStatus.Done);

            var result = await handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeTrue();
        }
    }
}