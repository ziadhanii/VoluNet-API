using API.Abstractions;
using Core.DTOs.Chatbot;

namespace API.Controllers;

[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class ChatbotController(IChatbotService chatbotService) : BaseApiController
{
    
    
    
    
    
    
    [HttpPost("")]
    public async Task<IActionResult> GenerateText([FromBody] MessageRequest request)
    {
        var result = await chatbotService.GenerateResponseAsync(request.Message);

        return result.IsSuccess
            ? Ok(new MessageResponse(result.Value!))
            : result.ToProblem();
    }
}
