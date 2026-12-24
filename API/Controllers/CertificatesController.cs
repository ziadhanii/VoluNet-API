namespace API.Controllers;

public class CertificatesController(ICertificateService certificateService) : BaseApiController
{
    [HttpPost]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [ProducesResponseType(typeof(HoursCertificateResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> IssueCertificate()
    {
        var result = await certificateService.IssueAsync(User.GetId(), BaseUrl());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [ProducesResponseType(typeof(List<HoursCertificateResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyCertificates()
    {
        var result = await certificateService.GetMineAsync(User.GetId(), BaseUrl());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("{code}")]
    [AllowAnonymous]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [ProducesResponseType(typeof(CertificateVerificationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> VerifyCertificate(string code)
    {
        var result = await certificateService.VerifyAsync(code);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("{code}/file")]
    [AllowAnonymous]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DownloadCertificate(string code)
    {
        var result = await certificateService.GeneratePdfAsync(code, BaseUrl());

        return result.IsSuccess
            ? File(result.Value, "application/pdf", $"certificate-{code.ToUpperInvariant()}.pdf")
            : result.ToProblem();
    }

    private string BaseUrl() => $"{Request.Scheme}://{Request.Host}{Request.PathBase}/Certificates";
}
