using API.Abstractions;
using Core.DTOs.Chatbot;

namespace API.Controllers;

[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class ChatbotController(IChatbotService chatbotService) : BaseApiController
{
    /// <summary>
    /// Generates a response text based on the input message.
    /// Validates if the message is related to volunteer work.
    /// </summary>
    /// <param name="request">The request containing the message to be analyzed.</param>
    /// <returns>A response containing the generated text or error message.</returns>
    [HttpPost("")]
    public async Task<IActionResult> GenerateText([FromBody] MessageRequest request)
    {
        var result = await chatbotService.GenerateResponseAsync(request.Message);

        return result.IsSuccess
            ? Ok(new MessageResponse(result.Value!))
            : result.ToProblem();
    }
}
