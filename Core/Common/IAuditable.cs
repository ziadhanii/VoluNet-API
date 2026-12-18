namespace Core.Common;

/// <summary>
/// Records who changed a row and when. The values are written by one interceptor
/// on save, never by the entity itself, so every important entity is audited the
/// same way.
/// </summary>
public interface IAuditable
{
    DateTime CreatedAt { get; set; }
    string? CreatedBy { get; set; }
    DateTime? UpdatedAt { get; set; }
    string? UpdatedBy { get; set; }
}
