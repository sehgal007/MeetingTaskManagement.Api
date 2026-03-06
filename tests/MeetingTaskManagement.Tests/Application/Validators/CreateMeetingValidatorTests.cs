using FluentAssertions;
using MeetingTaskManagement.Application.Commands.Meeting;
using MeetingTaskManagement.Application.Validators.Meeting;
using Xunit;

namespace MeetingTaskManagement.Tests.Application.Validators;

public class CreateMeetingValidatorTests
{
    [Fact]
    public void ShouldFail_WhenTitleIsEmpty()
    {
        var validator = new CreateMeetingCommandValidator();

        var command = new CreateMeetingCommand(
            "",
            "desc",
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(1),
            new List<string> { "Ankit" });

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }
}