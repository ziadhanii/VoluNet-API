using Core.Common;

namespace Core.Interfaces;

public interface IChatbotService
{
    Task<Result<string>> GenerateResponseAsync(string message);
}
