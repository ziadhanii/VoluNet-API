namespace Core.DTOs.Statistics;

public class CategoryPercentageResponse
{
    /// <summary>
    /// Gets or sets the category name.
    /// </summary>
    public string Category { get; set; }

    /// <summary>
    /// Gets or sets the percentage of completion for the category.
    /// </summary>
    public int Percentage { get; set; }
}