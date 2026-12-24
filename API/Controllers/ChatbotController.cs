
namespace API.Controllers;

[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class ChatbotController(IChatbotService chatbotService) : BaseApiController
{
    
    
    
    
    
    
    [HttpPost("")]
    [Authorize]
    public async Task<IActionResult> GenerateText([FromBody] MessageRequest request)
    {
        var result = await chatbotService.GenerateResponseAsync(request.Message);

        return result.IsSuccess
            ? Ok(new MessageResponse(result.Value!))
            : result.ToProblem();
    }
}
