namespace Core.Common;

/// <summary>
/// An image on its way in: the bytes, the name it arrived with and its content
/// type. Nothing here knows about the web framework, so the same contract works
/// for a form upload, a stream or a test.
/// </summary>
public sealed record ImageUpload(Stream Content, string FileName, string ContentType, long Length);
