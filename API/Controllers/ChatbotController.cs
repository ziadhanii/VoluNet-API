using DotnetGeminiSDK.Client.Interfaces;
using DotnetGeminiSDK.Model.Response;

namespace API.Controllers;

/// <summary>
/// Controller responsible for handling chatbot-related requests.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class ChatbotController(IGeminiClient geminiClient) : BaseApiController
{
    private static readonly HashSet<string> VolunteerKeywords =
    [
        "تطوع", "مساعدة", "فرصة تطوع", "العمل الخيري", "العمل التطوعي", "مبادرة تطوعية", "حملة تطوعية",
        "متطوع", "العمل المجتمعي", "تقديم المساعدة", "المساهمة في المجتمع", "الأنشطة التطوعية", "مشاريع خيرية",
        "جمع تبرعات", "العمل الجماعي", "المشاركة المجتمعية", "المساعدات الإنسانية", "التطوع في الأزمات",
        "خدمة المجتمع", "التعاون الاجتماعي", "العمل التطوعي للمحتاجين", "تقديم العون", "مساعدة الآخرين",
        "الفرق التطوعية", "برنامج تطوعي", "تدريب تطوعي", "تطوع في الأحداث", "خدمات تطوعية", "تطوع مع الجمعيات",
        "مشاركة في الأنشطة الخيرية", "مبادرات تطوعية", "العمل في الجمعيات الخيرية", "مشروع تطوعي",
        "تدريب المتطوعين",
        "دعم المجتمع", "رعاية الأيتام", "العمل مع ذوي الاحتياجات الخاصة", "العمل مع الفقراء", "خدمة المسنين",
        "تقديم الدعم النفسي", "حملات جمع تبرعات", "رعاية البيئات الفقيرة", "مشاريع خيرية للطوارئ", "رعاية البيئة",
        "العمل التطوعي في المدارس", "رعاية الأطفال الأيتام", "مساعدة المعاقين", "العمل مع كبار السن", "خدمات طارئة",
        "مشاريع اجتماعية", "مساعدة في الكوارث", "توزيع مساعدات", "العمل في مراكز الإيواء",
        "العمل مع الجمعيات الخيرية",
        "مساعدة الأسر الفقيرة", "العمل مع اللاجئين", "العمل في الملاجئ", "مشاريع للحد من الفقر",
        "التطوع في حملات البيئة",
        "مساعدة الناس", "خدمة الناس", "شغل خيرى", "مساعدة الفقراء", "مساعدة الغلابة", "خدمات اجتماعية",
        "مبادرات خيرية", "مشروعات خيرية", "خدمة المجتمع", "تطوع مع الناس", "دعم المحتاجين", "مساعدة كبار السن",
        "العمل مع الأطفال", "مساعدة المرضى", "جمع تبرعات للفقراء", "خدمة المحتاجين", "توزيع مساعدات",
        "مشاركة في حملات تطوعية", "العمل مع الجمعيات", "مشاريع تطوعية للمحتاجين", "مساعدة الأيتام",
        "رعاية المرضى", "دعم الأسر الفقيرة", "مساعدة في الكوارث", "دعم اللاجئين", "مساعدة في الأزمات",
        "فريق تطوعي", "تطوع في الشوارع", "تطوع في المدارس", "عمل اجتماعي", "مساعدة في الأحداث",
        "تطوع في المهرجانات",
        "مساعدة في توزيع الأطعمة", "توزيع شنط رمضان", "مساعدة في تدبير احتياجات الفقراء",
        "العمل مع الجمعيات الإنسانية",
        "دعم مرضى السرطان", "مساعدة في علاج المرضى", "حملات توعية", "مشروعات توعية بيئية", "تقديم الدعم النفسي",
        "العمل مع المصابين بالحروب", "مساعدة اللاجئين السوريين", "العمل مع النازحين", "مساعدة ضحايا الحروب",
        "تنظيم حملات تبرع بالدم", "العمل مع الأسر الفقيرة", "دعم القرى الفقيرة", "رعاية الحيوانات الضالة",
        "تدريب الأطفال على المهارات الحياتية", "دعم مشاريع الشباب"
    ];

    private const string EmptyMessageError = "الرسالة لا يمكن أن تكون فارغة";
    private const string FailedGenerationError = "فشل في توليد النص";
    private const string NotVolunteerRelatedError = "الرسالة يجب أن تكون متعلقة بالتطوع";

    /// <summary>
    /// Generates a response text based on the input message.
    /// Validates if the message is related to volunteer work.
    /// </summary>
    /// <param name="request">The request containing the message to be analyzed.</param>
    /// <returns>A response containing the generated text or error message.</returns>
    [HttpPost]
    public async Task<IActionResult> GenerateText([FromBody] MessageRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new ApiResponse(400, EmptyMessageError));

        if (!ContainsVolunteerKeyword(request.Message) && !await IsVolunteerRelated(request.Message))
            return BadRequest(new ApiResponse(400, NotVolunteerRelatedError));

        var responseText = await GetGeminiResponse(request.Message);

        if (string.IsNullOrEmpty(responseText))
            return BadRequest(new ApiResponse(500, FailedGenerationError));

        return Ok(new ApiResponse(200, responseText));
    }

    /// <summary>
    /// Checks if the given message contains any volunteer-related keywords.
    /// </summary>
    /// <param name="message">The message to be checked.</param>
    /// <returns>True if the message contains any volunteer-related keywords; otherwise, false.</returns>
    private static bool ContainsVolunteerKeyword(string message)
        => VolunteerKeywords.Any(keyword => message.Contains(keyword, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Analyzes the message to determine if it is related to volunteer work.
    /// Uses the Gemini API to perform the analysis.
    /// </summary>
    /// <param name="message">The message to be analyzed.</param>
    /// <returns>True if the message is related to volunteer work; otherwise, false.</returns>
    private async Task<bool> IsVolunteerRelated(string message)
    {
        var analysisResponse = await geminiClient.TextPrompt($"هل هذه الرسالة تتعلق بالتطوع؟ الرسالة: {message}");
        var analysisText = ExtractText(analysisResponse);
        return analysisText?.Contains("نعم", StringComparison.OrdinalIgnoreCase) ?? false;
    }

    /// <summary>
    /// Generates a response text from the Gemini API based on the given message.
    /// </summary>
    /// <param name="message">The message to be sent to the Gemini API.</param>
    /// <returns>The response text from the Gemini API.</returns>
    private async Task<string?> GetGeminiResponse(string message)
    {
        var response = await geminiClient.TextPrompt(message);
        return ExtractText(response);
    }

    /// <summary>
    /// Extracts the text content from the Gemini API response.
    /// </summary>
    /// <param name="response">The Gemini API response.</param>
    /// <returns>The extracted text content, or null if no content is found.</returns>
    private static string? ExtractText(GeminiMessageResponse? response)
        => response?.Candidates.FirstOrDefault()?
            .Content.Parts.FirstOrDefault()?
            .Text.Trim();
}

/// <summary>
/// Represents the request model containing the message to be analyzed.
/// </summary>
public class MessageRequest
{
    /// <summary>
    /// Gets or sets the message to be analyzed.
    /// </summary>
    public required string Message { get; set; }
}