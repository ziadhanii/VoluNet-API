namespace Core.Interfaces;

/// <summary>
/// Turns the file name stored on an entity into the absolute URL a client can load.
/// </summary>
public interface IImageUrlResolver
{
    string Resolve(string? storedFileName);
}
