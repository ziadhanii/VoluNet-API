using API.Caching;

using API.Caching;
namespace API.Controllers;

public class AttendanceController(IAttendanceService attendanceService, IQRCodeService qrCodeService)
    : BaseApiController
{
    [HttpGet("qr-code")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetQrCode()
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var qrCode = await qrCodeService.GenerateQRCodeAsync(charityId);
        if (qrCode.IsFailure)
            return Result.Failure(qrCode.Error).ToProblem();

        return File(qrCode.Value, "image/png");
    }

    [HttpGet("qr-code/file")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetQrCodeAsPdf()
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var qrCode = await qrCodeService.GenerateQRCodePdfAsync(charityId);
        if (qrCode.IsFailure)
            return Result.Failure(qrCode.Error).ToProblem();

        return File(qrCode.Value, "application/pdf", $"QRCode-{charityId}.pdf");
    }

    [HttpPost("scans")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> ScanQrCode([FromBody] QrCodeScanRequest request)
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var isValid = await qrCodeService.ValidateQRCodeAsync(request.QRCodeData, volunteerId);
        if (!isValid)
            return Result.Failure(AttendanceErrors.InvalidQRCode).ToProblem();

        var parts = request.QRCodeData.Split('|');
        var charityId = parts[0];

        var currentAttendance = await attendanceService.GetCurrentAttendanceAsync(volunteerId, charityId);
        if (currentAttendance == null)
        {
            var result = await attendanceService.CheckInAsync(volunteerId, charityId, request.Notes);
            return result.IsSuccess
                ? Ok(new QrCodeScanResponse("Checked in successfully", result.Value!))
                : result.ToProblem();
        }
        else
        {
            var result = await attendanceService.CheckOutAsync(volunteerId, charityId, request.Notes);
            return result.IsSuccess
                ? Ok(new QrCodeScanResponse("Checked out successfully", result.Value!))
                : result.ToProblem();
        }
    }

    
    
    
    
    [HttpGet("events/{opportunityId:int}/qr-code")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetEventQr(int opportunityId)
    {
        var result = await attendanceService.CreateEventQrAsync(opportunityId, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    [HttpPost("event-scans")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> ScanEvent([FromBody] QrCodeScanRequest request)
    {
        var result = await attendanceService.ScanEventAsync(request.QRCodeData, User.GetId(), request.Notes);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    [HttpPost("{attendanceId:int}/confirm")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> ConfirmAttendance(int attendanceId, [FromBody] ConfirmAttendanceRequest request)
    {
        var result = await attendanceService.ConfirmAttendanceAsync(attendanceId, request.Hours, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    [HttpPost("{attendanceId:int}/reject")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> RejectAttendance(int attendanceId, [FromBody] RejectAttendanceRequest request)
    {
        var result = await attendanceService.RejectAttendanceAsync(attendanceId, request.Reason, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpPost("{attendanceId:int}/proofs")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> AddProofs(int attendanceId, [FromForm] AttendanceProofRequest request)
    {
        var images = request.Images
            .Select(f => new ImageUpload(f.OpenReadStream(), f.FileName, f.ContentType, f.Length))
            .ToList();

        var result = await attendanceService.AddProofsAsync(attendanceId, images, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("reports")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportReport([FromQuery] int opportunityId)
    {
        var result = await attendanceService.ExportOpportunityReportAsync(opportunityId, User.GetId());

        return result.IsSuccess
            ? File(result.Value, "text/csv", $"attendance-{opportunityId}.csv")
            : result.ToProblem();
    }

    [HttpGet("pending/{opportunityId:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetPendingAttendance(int opportunityId)
    {
        var result = await attendanceService.GetPendingAttendanceAsync(opportunityId, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    [HttpGet("record/{volunteerId}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetVolunteerRecordForCharity(string volunteerId)
    {
        var result = await attendanceService.GetVolunteerRecordForCharityAsync(volunteerId, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    [HttpGet("record")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetVolunteerRecord()
    {
        var result = await attendanceService.GetVolunteerRecordAsync(User.GetId()!);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet]
    [Authorize(Roles = Roles.Volunteer + "," + Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetAttendance([FromQuery] AttendanceFilterRequest request)
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        if (User.IsInRole(Roles.Volunteer))
        {
            var volunteerResult = await attendanceService.GetVolunteerAttendanceAsync(
                userId, request.StartDate, request.EndDate, request.Page, request.PageSize);

            return volunteerResult.IsSuccess
                ? Ok(new PagedResponse<AttendanceDto>(volunteerResult.Value.Attendances,
                    volunteerResult.Value.TotalCount))
                : volunteerResult.ToProblem();
        }

        var charityResult = await attendanceService.GetCharityAttendanceAsync(
            userId, request.StartDate, request.EndDate, request.Page, request.PageSize);

        return charityResult.IsSuccess
            ? Ok(new PagedResponse<AttendanceDto>(charityResult.Value.Attendances, charityResult.Value.TotalCount))
            : charityResult.ToProblem();
    }
}
