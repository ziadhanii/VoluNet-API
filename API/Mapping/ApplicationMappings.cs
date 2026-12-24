namespace API.Mapping;

public static class ApplicationMappings
{
    public static void Configure(TypeAdapterConfig config)
    {
        config.NewConfig<VolunteerInOpportunity, OpportunityApplicationResponse>()
            .Map(destination => destination.OpportunityTitle, source => source.Opportunity.Title)
            .Map(destination => destination.PictureUrl, source => source.Opportunity.PictureUrl)
            .Map(destination => destination.Status, source => source.Status.ToString())
            .Map(destination => destination.Rating, source => source.Rating);

        config.NewConfig<VolunteerInOpportunity, VolunteerOpportunityResponse>()
            .Map(destination => destination.Status, source => source.Status.ToString())
            .Map(destination => destination.OpportunityName, source => source.Opportunity.Title)
            .Map(destination => destination.ApplicationDate, source => source.ApplicationDate)
            .Map(destination => destination.VolunteerName, source => source.Volunteer.User.FullName)
            .Map(destination => destination.TotalVolunteerCount, source => source.Opportunity.TotalVolunteerCount)
            .Map(destination => destination.ApprovedVolunteerCount, source => source.Opportunity.ApprovedVolunteerCount)
            .Map(destination => destination.VolunteerEmail, source => source.Volunteer.User.Email)
            .Map(destination => destination.VolunteerPhone, source => source.Volunteer.User.PhoneNumber)
            .Map(destination => destination.VolunteerId, source => source.VolunteerId)
            .Map(destination => destination.PictureUrl, source => source.Opportunity.PictureUrl)
            .Map(destination => destination.VolunteerPictureUrl, source => source.Volunteer.User.PictureUrl)
            .Map(destination => destination.RejectionReason,
                source => source.Status == VolunteerOpportunityStatus.Rejected ? source.RejectionReason : "لا يوجد")
            .Map(destination => destination.Rating, source => source.Rating);
    }
}
