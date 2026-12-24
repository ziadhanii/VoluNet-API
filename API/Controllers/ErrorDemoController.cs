namespace API.Controllers;

public class ErrorDemoController : BaseApiController
{
    
    
    
    
    [HttpGet("unauthorized-401")]
    public IActionResult TriggerUnauthorized() => Problem(statusCode: StatusCodes.Status401Unauthorized);

    
    
    
    
    [HttpGet("bad-request-400")]
    public IActionResult TriggerBadRequest() => Problem(statusCode: StatusCodes.Status400BadRequest);

    
    
    
    
    [HttpGet("not-found-404")]
    public IActionResult TriggerNotFound() => Problem(statusCode: StatusCodes.Status404NotFound);

    
    
    
    
    [HttpGet("internal-error-500")]
    public IActionResult TriggerInternalError() => throw new Exception("This is a test exception.");

    
    
    
    
    [HttpGet("server-error-500")]
    public IActionResult TriggerServerError()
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
    public IActionResult TriggerValidationError(RegisterVolunteerRequest volunteerModel)
    {
        return Ok();
    }
}
