
namespace Core.Entities;

public class Opportunity : BaseEntity
{
    public string CharityId { get; set; }
    public Charity Charity { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public string Location { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public string? Requirements { get; set; }
    public string? PictureUrl { get; set; }

    public CategoryTypeEnum Category { get; set; }

    public int MaxVolunteers { get; set; }

    public int TotalVolunteerCount => VolunteerOpportunities.Count;

    public int ApprovedVolunteerCount =>
        VolunteerOpportunities.Count(vo => vo.Status == VolunteerOpportunityStatus.Approved);

    public int TotalHours { get; set; }
    public ICollection<VolunteerInOpportunity> VolunteerOpportunities { get; set; } = new List<VolunteerInOpportunity>();
    public ICollection<SavedOpportunity> Saves { get; set; } = new List<SavedOpportunity>();
}