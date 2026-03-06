using FluentAssertions;
using MeetingTaskManagement.Domain.Entities;
using MeetingTaskManagement.Infrastructure.Repositories;
using Xunit;

namespace MeetingTaskManagement.Tests.Infrastructure.Repositories;

public class InMemoryTaskRepositoryTests
{
    [Fact]
    public async Task ShouldAddTask()
    {
        var repo = new InMemoryTaskRepository();

        var task = new MeetingTask
        {
            MeetingId = Guid.NewGuid(),
            Title = "Task"
        };

        await repo.AddAsync(task);

        var result = await repo.GetByIdAsync(task.Id);

        result.Should().NotBeNull();
    }
}