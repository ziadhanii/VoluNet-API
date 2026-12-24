namespace Core.Errors;

public static class ChatbotErrors
{
    public static readonly Error EmptyMessage = new("Chatbot.EmptyMessage", "الرسالة لا يمكن أن تكون فارغة", 400);
    public static readonly Error NotVolunteerRelated = new("Chatbot.NotVolunteerRelated", "الرسالة يجب أن تكون متعلقة بالتطوع", 400);
    public static readonly Error NotConfigured = new("Chatbot.NotConfigured", "خدمة المساعد غير مهيأة", 500);
    public static readonly Error GenerationFailed = new("Chatbot.GenerationFailed", "فشل في توليد النص", 500);
}
