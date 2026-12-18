
namespace Core.Interfaces;

public interface IChatbotService
{
    Task<Result<string>> GenerateResponseAsync(string message);
}
