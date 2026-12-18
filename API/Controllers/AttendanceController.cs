using API.Caching;

using API.Caching;
namespace API.Controllers;

public class AttendanceController(IAttendanceService attendanceService, IQRCodeService qrCodeService)
    : BaseApiController
{
    [HttpGet("qrcode")]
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

    [HttpGet("qrcode-pdf")]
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

    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("qr-test-for-mobile-app-in-swagger-to-integration")]
    [Cache(CacheResource.AttendanceQrCode, 300)]
    public async Task<IActionResult> Test()
    {
        const string charityId = "2bd05bcf-ab2e-481e-83d4-94cdf63360e3";
        var qrCode = await qrCodeService.GenerateQRCodeAsync(charityId);
        if (qrCode.IsFailure)
            return Result.Failure(qrCode.Error).ToProblem();

        return File(qrCode.Value, "image/png");
    }

    [HttpPost("scan")]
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

    
    
    
    
    [HttpGet("event-qr/{opportunityId:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetEventQr(int opportunityId)
    {
        var result = await attendanceService.CreateEventQrAsync(opportunityId, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    [HttpPost("event-scan")]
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

    [HttpGet("volunteer")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetVolunteerAttendance([FromQuery] AttendanceFilterRequest request)
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var result = await attendanceService.GetVolunteerAttendanceAsync(
            volunteerId, request.StartDate, request.EndDate, request.Page, request.PageSize);

        return result.IsSuccess
            ? Ok(new PagedResponse<AttendanceDto>(result.Value.Attendances, result.Value.TotalCount))
            : result.ToProblem();
    }

    [HttpGet("charity")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetCharityAttendance([FromQuery] AttendanceFilterRequest request)
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var result = await attendanceService.GetCharityAttendanceAsync(
            charityId, request.StartDate, request.EndDate, request.Page, request.PageSize);

        return result.IsSuccess
            ? Ok(new PagedResponse<AttendanceDto>(result.Value.Attendances, result.Value.TotalCount))
            : result.ToProblem();
    }
}
