using FluentAssertions;
using MediatR;
using MeetingTaskManagement.Api.Controllers;
using MeetingTaskManagement.Application.DTOs.Meeting;
using MeetingTaskManagement.Application.Queries.Meeting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace MeetingTaskManagement.Tests.API.Controllers;

public class MeetingsControllerTests
{
    [Fact]
    public async Task GetMeetingById_ShouldReturnOk()
    {
        var mediator = new Mock<IMediator>();

        mediator.Setup(x =>
            x.Send(It.IsAny<GetMeetingByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MeetingDto { Id = Guid.NewGuid(), Title = "Test" });

        var controller = new MeetingsController(mediator.Object, logger: NullLogger<MeetingsController>.Instance);

        var result = await controller.GetMeetingById(Guid.NewGuid());

        result.Should().BeOfType<OkObjectResult>();
    }
}