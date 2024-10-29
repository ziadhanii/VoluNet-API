using API.Errors;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class BuggyController : BaseApiController
{
    [HttpGet("unauthorized-401")]
    public IActionResult GetUnauthorized() =>
        Unauthorized(new ApiResponse(401));

    [HttpGet("bad-request-400")]
    public IActionResult GetBadRequest() =>
        BadRequest(new ApiResponse(400));

    [HttpGet("not-found-404")]
    public IActionResult GetNotFound() =>
        NotFound(new ApiResponse(404));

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
            return StatusCode(500, new ApiResponse(500));
        }
    }


    // [HttpPost("validation-error")]
    // public IActionResult GetValidationError([FromBody] CreateProductDto product)
    // {
    //     if (product == null || string.IsNullOrWhiteSpace(product.Name))
    //         return BadRequest(new ApiResponse(422));
    //
    //     return Ok(new ApiResponse(200, "Product created successfully."));
    // }
}