namespace API.Controllers;

/// <summary>
/// Every controller inherits the route and the JSON setup from here and nothing
/// else: a result is turned into a response in the action itself, the same way in
/// every action, so there is one shape to read.
/// </summary>
[ApiController]
[Route("[controller]")]
public class BaseApiController : ControllerBase
{
}
