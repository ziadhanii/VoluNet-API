namespace Infrastructure.Services;

public class EmailTemplateRenderer : IEmailTemplateRenderer
{
    private const string TemplateFolder = "Templates/Emails";

    private static readonly ConcurrentDictionary<string, string> Templates = new();

    public string Render(string templateName, IReadOnlyDictionary<string, string> tokens)
    {
        var template = Templates.GetOrAdd(templateName, ReadTemplate);

        return tokens.Aggregate(template,
            (rendered, token) => rendered.Replace($"{{{{{token.Key}}}}}", token.Value));
    }

    private static string ReadTemplate(string templateName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, TemplateFolder, $"{templateName}.html");

        if (!File.Exists(path))
            throw new FileNotFoundException($"The email template '{templateName}' was not found.", path);

        return File.ReadAllText(path);
    }
}
