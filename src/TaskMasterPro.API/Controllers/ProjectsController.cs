using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskMasterPro.Application.Projects.Commands.CreateProject;
using TaskMasterPro.Application.Projects.Commands.DeleteProject;
using TaskMasterPro.Application.Projects.Commands.UpdateProject;
using TaskMasterPro.Application.Projects.Queries.GetProjectById;
using TaskMasterPro.Application.Projects.Queries.GetProjects;
using TaskMasterPro.Domain.Enums;

namespace TaskMasterPro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProjectsController(IMediator mediator) => _mediator = mediator;

    /// <summary>Get all projects, optionally filtered by owner.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? ownerId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetProjectsQuery(ownerId), ct);
        return Ok(result);
    }

    /// <summary>Get a project by ID with its tasks.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetProjectByIdQuery(id), ct);
        return Ok(result);
    }

    /// <summary>Create a new project.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest request, CancellationToken ct)
    {
        var command = new CreateProjectCommand(request.Name, request.Description, request.OwnerId, request.Deadline);
        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess) return BadRequest(result.Error);
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>Update an existing project.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProjectRequest request, CancellationToken ct)
    {
        var command = new UpdateProjectCommand(id, request.Name, request.Description, request.Deadline);
        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok(result.Value);
    }

    /// <summary>Delete a project.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteProjectCommand(id), ct);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return NoContent();
    }
}

public record CreateProjectRequest(string Name, string? Description, string OwnerId, DateTime? Deadline);
public record UpdateProjectRequest(string Name, string? Description, DateTime? Deadline);

