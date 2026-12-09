using Mscc.GenerativeAI;

namespace API.Controllers;

[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class ChatbotController : BaseApiController
{
    private static readonly HashSet<string> VolunteerKeywords = new HashSet<string>
     {
         "تطوع", "مساعدة", "فرصة تطوع", "العمل الخيري", "العمل التطوعي", "مبادرة تطوعية", "حملة تطوعية",
         "متطوع", "العمل المجتمعي", "تقديم المساعدة", "المساهمة في المجتمع", "الأنشطة التطوعية", "مشاريع خيرية",
         "جمع تبرعات", "العمل الجماعي", "المشاركة المجتمعية", "المساعدات الإنسانية", "التطوع في الأزمات",
         "خدمة المجتمع", "التعاون الاجتماعي", "العمل التطوعي للمحتاجين", "تقديم العون", "مساعدة الآخرين",
         "الفرق التطوعية", "برنامج تطوعي", "تدريب تطوعي", "تطوع في الأحداث", "خدمات تطوعية", "تطوع مع الجمعيات",
         "مشاركة في الأنشطة الخيرية", "مبادرات تطوعية", "العمل في الجمعيات الخيرية", "مشروع تطوعي",
         "تدريب المتطوعين", "دعم المجتمع", "رعاية الأيتام", "العمل مع ذوي الاحتياجات الخاصة", "العمل مع الفقراء",
         "خدمة المسنين", "تقديم الدعم النفسي", "حملات جمع تبرعات", "رعاية البيئات الفقيرة", "مشاريع خيرية للطوارئ",
         "رعاية البيئة", "العمل التطوعي في المدارس", "رعاية الأطفال الأيتام", "مساعدة المعاقين", "العمل مع كبار السن",
         "خدمات طارئة", "مشاريع اجتماعية", "مساعدة في الكوارث", "توزيع مساعدات", "العمل في مراكز الإيواء",
         "العمل مع الجمعيات الخيرية", "مساعدة الأسر الفقيرة", "العمل مع اللاجئين", "العمل في الملاجئ",
         "مشاريع للحد من الفقر", "التطوع في حملات البيئة", "مساعدة الناس", "خدمة الناس", "شغل خيرى", "مساعدة الفقراء",
         "مساعدة الغلابة", "خدمات اجتماعية", "مبادرات خيرية", "مشروعات خيرية", "خدمة المجتمع", "تطوع مع الناس",
         "دعم المحتاجين", "مساعدة كبار السن", "العمل مع الأطفال", "مساعدة المرضى", "جمع تبرعات للفقراء",
         "خدمة المحتاجين", "توزيع مساعدات", "مشاركة في حملات تطوعية", "العمل مع الجمعيات", "مشاريع تطوعية للمحتاجين",
         "مساعدة الأيتام", "رعاية المرضى", "دعم الأسر الفقيرة", "مساعدة في الكوارث", "دعم اللاجئين", "مساعدة في الأزمات",
         "فريق تطوعي", "تطوع في الشوارع", "تطوع في المدارس", "عمل اجتماعي", "مساعدة في الأحداث", "تطوع في المهرجانات",
         "مساعدة في توزيع الأطعمة", "توزيع شنط رمضان", "مساعدة في تدبير احتياجات الفقراء", "العمل مع الجمعيات الإنسانية",
         "دعم مرضى السرطان", "مساعدة في علاج المرضى", "حملات توعية", "مشروعات توعية بيئية", "تقديم الدعم النفسي",
         "العمل مع المصابين بالحروب", "مساعدة اللاجئين السوريين", "العمل مع النازحين", "مساعدة ضحايا الحروب",
         "تنظيم حملات تبرع بالدم", "العمل مع الأسر الفقيرة", "دعم القرى الفقيرة", "رعاية الحيوانات الضالة",
         "تدريب الأطفال على المهارات الحياتية", "دعم مشاريع الشباب"
     };

    private const string EmptyMessageError = "الرسالة لا يمكن أن تكون فارغة";
    private const string FailedGenerationError = "فشل في توليد النص";
    private const string NotVolunteerRelatedError = "الرسالة يجب أن تكون متعلقة بالتطوع";

    private readonly GoogleAI _googleAI;
    private readonly GenerativeModel _model;

    public ChatbotController()
    {
        const string apiKey = "AIzaSyDNO3-xhg4L4jTjM5r9gDFUFmJxZ71kl-4";
        _googleAI = new GoogleAI(apiKey: apiKey);
        _model = _googleAI.GenerativeModel(model: Model.Gemini20FlashExperimental);
    }

    /// <summary>
    /// Generates a response text based on the input message.
    /// Validates if the message is related to volunteer work.
    /// </summary>
    /// <param name="request">The request containing the message to be analyzed.</param>
    /// <returns>A response containing the generated text or error message.</returns>
    [HttpPost("")]
    public async Task<IActionResult> GenerateText([FromBody] MessageRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new ApiResponse(400, EmptyMessageError));

        if (!ContainsVolunteerKeyword(request.Message))
            return BadRequest(new ApiResponse(400, NotVolunteerRelatedError));

        if (!await IsVolunteerRelated(request.Message))
            return BadRequest(new ApiResponse(400, NotVolunteerRelatedError));

        var responseText = await GenerateResponseFromGemini(request.Message);

        if (string.IsNullOrEmpty(responseText))
            return BadRequest(new ApiResponse(500, FailedGenerationError));

        return Ok(new ApiResponse(200, responseText));
    }


    private static bool ContainsVolunteerKeyword(string message)
        => VolunteerKeywords.Any(keyword => message.Contains(keyword, StringComparison.OrdinalIgnoreCase));

    private async Task<bool> IsVolunteerRelated(string message)
    {
        var analysisResponse = await _model.GenerateContent($"هل هذه الرسالة تتعلق بالتطوع؟ الرسالة: {message}");
        return analysisResponse?.Text.Contains("نعم", StringComparison.OrdinalIgnoreCase) ?? false;
    }


    private async Task<string?> GenerateResponseFromGemini(string message)
    {
        var response = await _model.GenerateContent(message);
        
        return response?.Text?.Trim();
    }
}

public class MessageRequest
{
    public required string Message { get; set; }
}