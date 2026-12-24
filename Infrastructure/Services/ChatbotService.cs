using Mscc.GenerativeAI;

namespace Infrastructure.Services;

public class ChatbotService : IChatbotService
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

    private readonly string _apiKey;
    private readonly GoogleAI _googleAI;
    private readonly GenerativeModel _model;

    public ChatbotService(IConfiguration configuration)
    {
        _apiKey = configuration["Chatbot:GeminiApiKey"] ?? string.Empty;

        _googleAI = new GoogleAI(apiKey: _apiKey);
        _model = _googleAI.GenerativeModel(model: Model.Gemini20FlashExperimental);
    }

    public async Task<Result<string>> GenerateResponseAsync(string message)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            return Result.Failure<string>(ChatbotErrors.NotConfigured);

        if (string.IsNullOrWhiteSpace(message))
            return Result.Failure<string>(ChatbotErrors.EmptyMessage);

        if (!ContainsVolunteerKeyword(message))
            return Result.Failure<string>(ChatbotErrors.NotVolunteerRelated);

        if (!await IsVolunteerRelated(message))
            return Result.Failure<string>(ChatbotErrors.NotVolunteerRelated);

        var responseText = await GenerateResponseFromGemini(message);

        if (string.IsNullOrEmpty(responseText))
            return Result.Failure<string>(ChatbotErrors.GenerationFailed);

        return Result.Success(responseText);
    }

    private static bool ContainsVolunteerKeyword(string message)
        => VolunteerKeywords.Any(keyword => message.Contains(keyword, StringComparison.OrdinalIgnoreCase));

    private async Task<bool> IsVolunteerRelated(string message)
    {
        var analysisResponse = await _model.GenerateContent($"هل هذه الرسالة تتعلق بالتطوع؟ الرسالة: {message}");
        return analysisResponse?.Text?.Contains("نعم", StringComparison.OrdinalIgnoreCase) ?? false;
    }

    private async Task<string?> GenerateResponseFromGemini(string message)
    {
        var response = await _model.GenerateContent(message);

        return response?.Text?.Trim();
    }
}
