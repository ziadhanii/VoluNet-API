using API.Abstractions;
using API.Helpers.Cache;
using Core.Abstractions;
using Core.Abstractions.Errors;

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
        return File(qrCode, "image/png");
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
                ? Ok(new { Message = "Checked in successfully", Attendance = result.Value })
                : result.ToProblem();
        }
        else
        {
            var result = await attendanceService.CheckOutAsync(volunteerId, charityId, request.Notes);
            return result.IsSuccess
                ? Ok(new { Message = "Checked out successfully", Attendance = result.Value })
                : result.ToProblem();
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
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var result = await attendanceService.GetVolunteerAttendanceAsync(
            volunteerId, startDate, endDate, page, pageSize);

        return result.IsSuccess
            ? Ok(new { result.Value.Attendances, result.Value.TotalCount })
            : result.ToProblem();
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
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var result = await attendanceService.GetCharityAttendanceAsync(
            charityId, startDate, endDate, page, pageSize);

        return result.IsSuccess
            ? Ok(new { result.Value.Attendances, result.Value.TotalCount })
            : result.ToProblem();
    }
}

public record QrCodeScanRequest(string QRCodeData, string? Notes = null);
