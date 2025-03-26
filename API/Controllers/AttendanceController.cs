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
            return Unauthorized();

        var qrCode = await qrCodeService.GenerateQRCodeAsync(charityId);
        return File(qrCode, "image/png");
    }

    [HttpPost("scan")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> ScanQRCode([FromBody] QrCodeScanRequest request)
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Unauthorized();

        var isValid = await qrCodeService.ValidateQRCodeAsync(request.QRCodeData, volunteerId);
        if (!isValid)
            return BadRequest("Invalid QR code");

        var parts = request.QRCodeData.Split('|');
        var charityId = parts[0];

        var currentAttendance = await attendanceService.GetCurrentAttendanceAsync(volunteerId, charityId);
        if (currentAttendance == null)
        {
            // Check in
            var attendance = await attendanceService.CheckInAsync(volunteerId, charityId, request.Notes);
            return Ok(new { Message = "Checked in successfully", Attendance = attendance });
        }
        else
        {
            // Check out
            var attendance = await attendanceService.CheckOutAsync(volunteerId, charityId, request.Notes);
            return Ok(new { Message = "Checked out successfully", Attendance = attendance });
        }
    }

    [HttpGet("volunteer")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetVolunteerAttendance(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Unauthorized();

        var (attendances, totalCount) = await attendanceService.GetVolunteerAttendanceAsync(
            volunteerId, startDate, endDate, page, pageSize);

        return Ok(new { Attendances = attendances, TotalCount = totalCount });
    }

    [HttpGet("charity")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetCharityAttendance(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Unauthorized();

        var (attendances, totalCount) = await attendanceService.GetCharityAttendanceAsync(
            charityId, startDate, endDate, page, pageSize);

        return Ok(new { Attendances = attendances, TotalCount = totalCount });
    }
}

public class QrCodeScanRequest
{
    public string QRCodeData { get; set; }
    public string Notes { get; set; }
}