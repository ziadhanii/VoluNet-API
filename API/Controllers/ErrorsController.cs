using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace API.Controllers;

[Route("errors/{code:int}")]
[ApiController]
[ApiExplorerSettings(IgnoreApi = true)]
public class ErrorsController : ControllerBase
{
    public ActionResult Error(int code)
        => new ObjectResult(new ProblemDetails
        {
            Status = code,
            Title = ReasonPhrases.GetReasonPhrase(code),
            Type = $"https://httpstatuses.io/{code}"
        })
        {
            StatusCode = code
        };
}
