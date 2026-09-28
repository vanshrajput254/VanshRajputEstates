using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VanshRajputEstates.Application.DTOs.Projects;
using VanshRajputEstates.Application.Interfaces;
using VanshRajputEstates.Domain.Exceptions;

namespace VanshRajputEstates.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService) => _projectService = projectService;

    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetAll() => Ok(await _projectService.GetAllAsync());

    [HttpGet("{slug}")]
    public async Task<ActionResult<ProjectDto>> GetBySlug(string slug)
    {
        try
        {
            return Ok(await _projectService.GetBySlugAsync(slug));
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProjectDto>> Create(UpsertProjectDto dto)
    {
        var created = await _projectService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetBySlug), new { slug = created.Slug }, created);
    }

    [HttpPut("{slug}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProjectDto>> Update(string slug, UpsertProjectDto dto)
    {
        try
        {
            return Ok(await _projectService.UpdateAsync(slug, dto));
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{slug}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string slug)
    {
        try
        {
            await _projectService.DeleteAsync(slug);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>Loads the bundled 6-project demo dataset into the database.
    /// Only runs if the Projects table is currently empty.</summary>
    [HttpPost("seed-demo-data")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SeedDemoData()
    {
        await _projectService.SeedDemoDataAsync();
        return Ok(new { message = "Demo data loaded." });
    }
}
