namespace API.Controllers;

public class AttendanceController(
    IAttendanceCheckInService checkInService,
    IAttendanceVerificationService verificationService,
    IAttendanceRecordService recordService,
    IQRCodeService qrCodeService)
    : BaseApiController
{
    [HttpGet("qr-code")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetQrCode()
    {
        var result = await qrCodeService.GenerateQRCodeAsync(User.GetId());

        return result.IsSuccess ? File(result.Value!, "image/png") : result.ToProblem();
    }

    [HttpGet("qr-code/file")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetQrCodeAsPdf()
    {
        var charityId = User.GetId();
        var result = await qrCodeService.GenerateQRCodePdfAsync(charityId);

        return result.IsSuccess
            ? File(result.Value!, "application/pdf", $"QRCode-{charityId}.pdf")
            : result.ToProblem();
    }

    [HttpPost("scans")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> ScanQrCode([FromBody] QrCodeScanRequest request)
    {
        var result = await checkInService.ScanCharityQrAsync(request, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("events/{opportunityId:int}/qr-code")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetEventQrCode(int opportunityId)
    {
        var result = await checkInService.CreateEventQrAsync(opportunityId, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("event-scans")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> ScanEvent([FromBody] QrCodeScanRequest request)
    {
        var result = await checkInService.ScanEventAsync(request.QRCodeData, User.GetId(), request.Notes);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("{attendanceId:int}/confirm")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> ConfirmAttendance(int attendanceId, [FromBody] ConfirmAttendanceRequest request)
    {
        var result = await verificationService.ConfirmAttendanceAsync(attendanceId, request.Hours, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("{attendanceId:int}/reject")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> RejectAttendance(int attendanceId, [FromBody] RejectAttendanceRequest request)
    {
        var result = await verificationService.RejectAttendanceAsync(attendanceId, request.Reason, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("{attendanceId:int}/proofs")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> AddProofs(int attendanceId, [FromForm] AttendanceProofForm request)
    {
        var result = await verificationService.AddProofsAsync(attendanceId, request.ToRequest().Images, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("reports")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportReport([FromQuery] int opportunityId)
    {
        var result = await recordService.ExportOpportunityReportAsync(opportunityId, User.GetId());

        return result.IsSuccess
            ? File(result.Value!, "text/csv", $"attendance-{opportunityId}.csv")
            : result.ToProblem();
    }

    [HttpGet("pending/{opportunityId:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetPendingAttendance(int opportunityId)
    {
        var result = await verificationService.GetPendingAttendanceAsync(opportunityId, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("record/{volunteerId}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetVolunteerRecordForCharity(string volunteerId)
    {
        var result = await recordService.GetVolunteerRecordForCharityAsync(volunteerId, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("record")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetVolunteerRecord()
    {
        var result = await recordService.GetVolunteerRecordAsync(User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet]
    [Authorize(Roles = Roles.Volunteer + "," + Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetAttendance([FromQuery] AttendanceFilterRequest request)
    {
        var result = await recordService.GetAttendanceAsync(request, User.GetId(), User.IsInRole(Roles.Volunteer));

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
