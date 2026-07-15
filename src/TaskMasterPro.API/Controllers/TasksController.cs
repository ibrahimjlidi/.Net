using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskMasterPro.Application.Tasks.Commands.CreateTask;
using TaskMasterPro.Application.Tasks.Commands.DeleteTask;
using TaskMasterPro.Application.Tasks.Commands.UpdateTaskStatus;
using TaskMasterPro.Application.Tasks.Queries.GetTaskById;
using TaskMasterPro.Application.Tasks.Queries.GetTasksByProject;
using TaskMasterPro.Domain.Enums;

namespace TaskMasterPro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator) => _mediator = mediator;

    /// <summary>Get all tasks for a project.</summary>
    [HttpGet("project/{projectId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByProject(Guid projectId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetTasksByProjectQuery(projectId), ct);
        return Ok(result);
    }

    /// <summary>Get a task by ID with its comments.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetTaskByIdQuery(id), ct);
        return Ok(result);
    }

    /// <summary>Create a new task.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request, CancellationToken ct)
    {
        var command = new CreateTaskCommand(
            request.Title, request.ProjectId, request.Description,
            request.Priority, request.DueDate, request.AssigneeId);

        var result = await _mediator.Send(command, ct);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>Update the status of a task.</summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdateTaskStatusCommand(id, request.Status), ct);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok(result.Value);
    }

    /// <summary>Delete a task.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteTaskCommand(id), ct);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return NoContent();
    }
}

public record CreateTaskRequest(
    string Title,
    Guid ProjectId,
    string? Description,
    TaskPriority Priority,
    DateTime? DueDate,
    string? AssigneeId
);

public record UpdateStatusRequest(ProjectTaskStatus Status);

