// using Mscc.GenerativeAI;
//
// namespace API.Controllers;
//
// public class GeminiController : BaseApiController
// {
//     private readonly GoogleAI _googleAI;
//     private readonly GenerativeModel _model;
//
//     public GeminiController()
//     {
//         const string apiKey = "AIzaSyDNO3-xhg4L4jTjM5r9gDFUFmJxZ71kl-4";
//         _googleAI = new GoogleAI(apiKey: apiKey);
//         _model = _googleAI.GenerativeModel(model: Model.Gemini20FlashExperimental);
//     }
//
//     [HttpPost("generate")]
//     public async Task<IActionResult> GenerateContent([FromBody] PromptRequest request)
//     {
//         if (string.IsNullOrWhiteSpace(request.Prompt))
//             return BadRequest("Prompt is required.");
//
//         var response = await _model.GenerateContent(request.Prompt);
//         
//         var processedText = response.Text.Replace("\n", " ");
//         
//         
//         return Ok(new { processedText });
//     }
// }
//
// public class PromptRequest
// {
//     public string Prompt { get; set; }
// }