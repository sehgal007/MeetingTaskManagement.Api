using FluentAssertions;
using MeetingTaskManagement.Application.Commands.Task;
using MeetingTaskManagement.Application.Validators.Task;
using MeetingTaskManagement.Domain.Enums;
using Xunit;
using TaskStatus = MeetingTaskManagement.Domain.Enums.TaskStatus;

namespace MeetingTaskManagement.Tests.Application.Validators;

public class CreateTaskValidatorTests
{
    private readonly CreateTaskCommandValidator _validator;

    public CreateTaskValidatorTests()
    {
        _validator = new CreateTaskCommandValidator();
    }

    [Fact]
    public void ShouldPass_WhenCommandIsValid()
    {
        var command = new CreateTaskCommand(
            Guid.NewGuid(),
            "Prepare Report",
            "Prepare the weekly report",
            DateTime.UtcNow.AddDays(1),
            TaskStatus.Todo);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ShouldFail_WhenMeetingIdIsEmpty()
    {
        var command = new CreateTaskCommand(
            Guid.Empty,
            "Task",
            "Description",
            DateTime.UtcNow.AddDays(1),
            TaskStatus.Todo);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ShouldFail_WhenTitleIsEmpty()
    {
        var command = new CreateTaskCommand(
            Guid.NewGuid(),
            "",
            "Description",
            DateTime.UtcNow.AddDays(1),
            TaskStatus.Todo);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ShouldFail_WhenTitleExceedsMaxLength()
    {
        var longTitle = new string('A', 201);

        var command = new CreateTaskCommand(
            Guid.NewGuid(),
            longTitle,
            "Description",
            DateTime.UtcNow.AddDays(1),
            TaskStatus.Todo);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ShouldFail_WhenDescriptionExceedsMaxLength()
    {
        var longDescription = new string('A', 1001);

        var command = new CreateTaskCommand(
            Guid.NewGuid(),
            "Task",
            longDescription,
            DateTime.UtcNow.AddDays(1),
            TaskStatus.Todo);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ShouldFail_WhenDueDateIsInvalid()
    {
        var command = new CreateTaskCommand(
            Guid.NewGuid(),
            "Task",
            "Description",
            DateTime.MinValue,
            TaskStatus.Todo);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ShouldFail_WhenStatusIsInvalid()
    {
        var command = new CreateTaskCommand(
            Guid.NewGuid(),
            "Task",
            "Description",
            DateTime.UtcNow.AddDays(1),
            (TaskStatus)999);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }
}