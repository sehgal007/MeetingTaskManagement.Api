using FluentAssertions;
using MeetingTaskManagement.Application.Common.Pagination;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Application.Queries.Meeting;
using MeetingTaskManagement.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace MeetingTaskManagement.Tests.Application.Queries;

public class GetAllMeetingsHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnPaginatedMeetings()
    {
        var repoMock = new Mock<IMeetingRepository>();
        var loggerMock = new Mock<ILogger<GetAllMeetingsHandler>>();

        var now = DateTime.UtcNow;

        repoMock.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<Meeting>
            {
                new Meeting
                {
                    Id = Guid.NewGuid(),
                    Title = "A",
                    Description = "Description A",
                    StartTime = now,
                    EndTime = now.AddHours(1),
                    Attendees = new List<string> { "alice@example.com" }
                },
                new Meeting
                {
                    Id = Guid.NewGuid(),
                    Title = "B",
                    Description = "Description B",
                    StartTime = now.AddHours(2),
                    EndTime = now.AddHours(3),
                    Attendees = new List<string> { "bob@example.com" }
                }
            });

        var handler = new GetAllMeetingsHandler(repoMock.Object, loggerMock.Object);

        var query = new GetAllMeetingsQuery(new PaginationRequest
        {
            PageNumber = 1,
            PageSize = 10
        });

        var result = await handler.Handle(query, CancellationToken.None);

        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
    }
}