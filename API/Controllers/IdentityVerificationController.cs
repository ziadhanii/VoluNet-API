using Bogus.DataSets;
using Core.DTOs.IdentityVerification;
using Core.Interfaces.Services;


namespace API.Controllers;

public class IdentityVerificationController(IIdentityVerificationService verificationService) : BaseApiController
{
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpPost("submit")]
    public async Task<IActionResult> SubmitVerification([FromForm] SubmitIdentityVerificationDto dto)
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        var result = await verificationService.SubmitVerificationAsync(volunteerId, dto);

        if (result == null)
            return BadRequest(new ApiResponse(400, "Failed to submit verification."));

        return Ok(result);
    }

    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        var result = await verificationService.GetVerificationStatusAsync(volunteerId);

        if (result == null)
            return NotFound(new ApiResponse(404, "Verification request not found."));

        return Ok(result);
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> UpdateStatus(int id, [FromForm] UpdateVerificationStatusDto dto)
    {
        var result = await verificationService.UpdateVerificationStatusAsync(id, dto.Status, dto.RejectionReason);

        if (result == null)
            return NotFound(new ApiResponse(404, "Verification request not found."));

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> GetAll()
    {
        var result = await verificationService.GetAllVerificationStatusAsync();
        return Ok(result);
    }
}