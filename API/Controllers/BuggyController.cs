namespace API.Controllers;

public class BuggyController : BaseApiController
{
    
    
    
    
    [HttpGet("unauthorized-401")]
    public IActionResult GetUnauthorized() => Problem(statusCode: StatusCodes.Status401Unauthorized);

    
    
    
    
    [HttpGet("bad-request-400")]
    public IActionResult GetBadRequest() => Problem(statusCode: StatusCodes.Status400BadRequest);

    
    
    
    
    [HttpGet("not-found-404")]
    public IActionResult GetNotFound() => Problem(statusCode: StatusCodes.Status404NotFound);

    
    
    
    
    [HttpGet("internal-error-500")]
    public IActionResult GetInternalError() => throw new Exception("This is a test exception.");

    
    
    
    
    [HttpGet("server-error-500")]
    public IActionResult GetServerError()
    {
        try
        {
            throw new Exception("This is a server error test.");
        }
        catch (Exception)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    
    
    
    
    
    [HttpPost("validation-error")]
    public IActionResult GetValidationError(RegisterVolunteerRequest volunteerModel)
    {
        return Ok();
    }
}
