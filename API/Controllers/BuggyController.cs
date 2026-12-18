namespace API.Controllers;

/// <summary>
/// Controller for handling various error responses for testing purposes.
/// </summary>
public class BuggyController : BaseApiController
{
    /// <summary>
    /// Returns a 401 Unauthorized response.
    /// </summary>
    /// <returns>An IActionResult representing the unauthorized response.</returns>
    [HttpGet("unauthorized-401")]
    public IActionResult GetUnauthorized() => Problem(statusCode: StatusCodes.Status401Unauthorized);

    /// <summary>
    /// Returns a 400 Bad Request response.
    /// </summary>
    /// <returns>An IActionResult representing the bad request response.</returns>
    [HttpGet("bad-request-400")]
    public IActionResult GetBadRequest() => Problem(statusCode: StatusCodes.Status400BadRequest);

    /// <summary>
    /// Returns a 404 Not Found response.
    /// </summary>
    /// <returns>An IActionResult representing the not found response.</returns>
    [HttpGet("not-found-404")]
    public IActionResult GetNotFound() => Problem(statusCode: StatusCodes.Status404NotFound);

    /// <summary>
    /// Throws an exception to simulate a 500 Internal Server Error.
    /// </summary>
    /// <returns>An IActionResult that does not return a value.</returns>
    [HttpGet("internal-error-500")]
    public IActionResult GetInternalError() => throw new Exception("This is a test exception.");

    /// <summary>
    /// Simulates a server error and returns a 500 Internal Server Error response.
    /// </summary>
    /// <returns>An IActionResult representing the server error response.</returns>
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

    /// <summary>
    /// Simulates a validation error for the provided volunteer registration data.
    /// </summary>
    /// <param name="volunteerModel">The volunteer registration data.</param>
    /// <returns>An IActionResult indicating the outcome of the validation.</returns>
    [HttpPost("validation-error")]
    public IActionResult GetValidationError(RegisterVolunteerRequest volunteerModel)
    {
        return Ok();
    }
}
