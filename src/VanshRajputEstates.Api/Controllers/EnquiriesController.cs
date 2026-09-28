using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VanshRajputEstates.Application.DTOs.Enquiries;
using VanshRajputEstates.Application.Interfaces;
using VanshRajputEstates.Domain.Exceptions;

namespace VanshRajputEstates.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnquiriesController : ControllerBase
{
    private readonly IEnquiryService _enquiryService;
    private readonly ICurrentUserService _currentUser;

    public EnquiriesController(IEnquiryService enquiryService, ICurrentUserService currentUser)
    {
        _enquiryService = enquiryService;
        _currentUser = currentUser;
    }

    /// <summary>Public — anyone can submit an enquiry, logged in or not.</summary>
    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<EnquiryDto>> Create(CreateEnquiryDto dto)
    {
        var result = await _enquiryService.CreateAsync(dto, _currentUser.UserId);
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<EnquiryDto>>> GetAll() => Ok(await _enquiryService.GetAllAsync());

    [HttpGet("mine")]
    [Authorize]
    public async Task<ActionResult<List<EnquiryDto>>> GetMine()
    {
        if (_currentUser.UserId is null) return Unauthorized();
        return Ok(await _enquiryService.GetMyEnquiriesAsync(_currentUser.UserId));
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EnquiryDto>> UpdateStatus(Guid id, UpdateLeadStatusDto dto)
    {
        try
        {
            return Ok(await _enquiryService.UpdateStatusAsync(id, dto));
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _enquiryService.DeleteAsync(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
