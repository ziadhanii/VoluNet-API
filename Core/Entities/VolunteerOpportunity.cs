using Core.Entities.Auth;

namespace Core.Entities;

public class VolunteerOpportunity :BaseEntity
{
    
    public string CharityId { get; set; }     
    public string Title { get; set; }         
    public string Description { get; set; }   
    public string Location { get; set; }      
    public DateTime StartDate { get; set; }   
    public DateTime EndDate { get; set; }     
    public string Requirements { get; set; }  
    public DateTime CreatedAt { get; set; }
    public Charity Charity { get; set; }
}