using FluentAssertions;
using MeetingTaskManagement.Domain.Entities;
using MeetingTaskManagement.Infrastructure.Repositories;
using Xunit;

namespace MeetingTaskManagement.Tests.Infrastructure.Repositories;

public class InMemoryMeetingRepositoryTests
{
    [Fact]
    public async Task ShouldAddAndRetrieveMeeting()
    {
        var repo = new InMemoryMeetingRepository();

        var start = DateTime.UtcNow;
        var meeting = new Meeting
        {
            Title = "Test meeting",
            Description = "A short description for the test meeting",
            StartTime = start,
            EndTime = start.AddHours(1),
            Attendees = new List<string>()
        };

        await repo.AddAsync(meeting);

        var result = await repo.GetByIdAsync(meeting.Id);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Test meeting");
    }
}