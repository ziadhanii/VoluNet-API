namespace Core.Common;

public sealed record DailyTaskDetails(
    string Title,
    string Description,
    int Hours,
    string? Instructions,
    string? Benefits,
    string? Location);

public sealed record DailyTaskChanges(
    string? Title,
    string? Description,
    int? Hours,
    string? Instructions,
    string? Benefits,
    string? Location);
