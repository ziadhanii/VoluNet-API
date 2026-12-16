using API.Abstractions;
using Core.Abstractions;

namespace API.Controllers;

[ApiController]
[Route("[controller]")]
public class BaseApiController : ControllerBase
{
    protected ActionResult HandleResult(Result result)
        => result.IsSuccess ? Ok() : result.ToProblem();

    protected ActionResult<T> HandleResult<T>(Result<T> result)
        => result.IsSuccess ? Ok(result.Value) : result.ToProblem();
}
