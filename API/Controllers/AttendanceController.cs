using API.Helpers.Cache;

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
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        var qrCode = await qrCodeService.GenerateQRCodeAsync(charityId);
        return File(qrCode, "image/png");
    }

    [HttpGet("qrcode-pdf")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetQrCodeAsPdf()
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));


        var qrCode = await qrCodeService.GenerateQRCodePdfAsync(charityId);
        return File(qrCode, "application/pdf", $"QRCode-{charityId}.pdf");
    }

    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("qr-test-for-mobile-app-in-swagger-to-integration")]
    [Cache(86000)]
    public async Task<IActionResult> Test()
    {
        const string charityId = "2bd05bcf-ab2e-481e-83d4-94cdf63360e3";
        var qrCode = await qrCodeService.GenerateQRCodeAsync(charityId);
        return File(qrCode, "image/png");
    }

    [HttpPost("scan")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> ScanQrCode([FromBody] QrCodeScanRequest request)
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));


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
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));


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
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));


        var (attendances, totalCount) = await attendanceService.GetCharityAttendanceAsync(
            charityId, startDate, endDate, page, pageSize);

        return Ok(new { Attendances = attendances, TotalCount = totalCount });
    }


    // [HttpGet("opportunity/{opportunityId:int}/qrcode")]
    // [Authorize(Roles = Roles.Charity)]
    // [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    // public async Task<IActionResult> GetOpportunityQrCode(int opportunityId)
    // {
    //     var charityId = User.GetId();
    //     if (string.IsNullOrEmpty(charityId))
    //         return Unauthorized();
    //
    //     var opportunity = await unitOfWork.Repository<Opportunity>()
    //         .GetFirstOrDefaultAsync(o => o.Id == opportunityId && o.CharityId == charityId);
    //
    //     if (opportunity == null)
    //         return NotFound(new ApiResponse(404, "Opportunity not found, or you don't have access to it"));
    //
    //     var qrCode = await qrCodeService.GenerateQRCodeAsync($"OPP|{opportunityId}");
    //     return File(qrCode, "image/png");
    // }
    //
    // [HttpPost("opportunity/scan")]
    // [Authorize(Roles = Roles.Volunteer)]
    // [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    // public async Task<IActionResult> ScanOpportunityQrCode([FromBody] QrCodeScanRequest request)
    // {
    //     var volunteerId = User.GetId();
    //     if (string.IsNullOrEmpty(volunteerId))
    //         return Unauthorized();
    //
    //     var isValid = await qrCodeService.ValidateQRCodeAsync(request.QRCodeData, volunteerId);
    //     if (!isValid)
    //         return BadRequest("Invalid QR code");
    //
    //     var parts = request.QRCodeData.Split('|');
    //     if (parts.Length != 2 || parts[0] != "OPP")
    //         return BadRequest("Invalid QR code format");
    //
    //     var opportunityId = int.Parse(parts[1]);
    //
    //     // التحقق من أن المتطوع مسجل في الفرصة
    //     var volunteerOpportunity = await _unitOfWork.Repository<VolunteerInOpportunity>()
    //         .GetFirstOrDefaultAsync(vo => vo.OpportunityId == opportunityId && vo.VolunteerId == volunteerId);
    //
    //     if (volunteerOpportunity == null)
    //         return BadRequest("You are not registered for this opportunity");
    //
    //     if (volunteerOpportunity.Status != VolunteerOpportunityStatus.Approved)
    //         return BadRequest("Your application for this opportunity is not approved yet");
    //
    //     var currentAttendance = await _unitOfWork.Repository<OpportunityAttendance>()
    //         .GetFirstOrDefaultAsync(a => a.OpportunityId == opportunityId &&
    //                                      a.VolunteerId == volunteerId &&
    //                                      a.CheckOutTime == null);
    //
    //     if (currentAttendance == null)
    //     {
    //         // تسجيل الحضور
    //         var attendance = new OpportunityAttendance
    //         {
    //             VolunteerId = volunteerId,
    //             OpportunityId = opportunityId,
    //             CheckInTime = DateTime.UtcNow,
    //             Status = AttendanceStatus.Present,
    //             Notes = request.Notes
    //         };
    //
    //         await _unitOfWork.Repository<OpportunityAttendance>().AddAsync(attendance);
    //         await _unitOfWork.CompleteAsync();
    //
    //         return Ok(new { Message = "Checked in successfully", Attendance = attendance });
    //     }
    //     else
    //     {
    //         // تسجيل المغادرة
    //         currentAttendance.CheckOutTime = DateTime.UtcNow;
    //         currentAttendance.Notes = request.Notes;
    //
    //         // تحديث ساعات التطوع
    //         var duration = currentAttendance.CheckOutTime.Value - currentAttendance.CheckInTime;
    //         var volunteer = await _unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
    //         if (volunteer != null)
    //         {
    //             volunteer.HoursForOpportunities = (volunteer.HoursForOpportunities ?? 0) +
    //                                               (int)duration.TotalHours;
    //             volunteer.TotalVolunteerHours = (volunteer.TotalVolunteerHours ?? 0) +
    //                                             (int)duration.TotalHours;
    //         }
    //
    //         await _unitOfWork.CompleteAsync();
    //         return Ok(new { Message = "Checked out successfully", Attendance = currentAttendance });
    //     }
    // }
}

public class QrCodeScanRequest
{
    public string QRCodeData { get; set; } = null!;
    public string Notes { get; set; } = null!;
}