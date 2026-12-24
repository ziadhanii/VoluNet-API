namespace API.Mapping;

public static class AttendanceMappings
{
    public static void Configure(TypeAdapterConfig config)
    {
        config.NewConfig<Attendance, AttendanceResponse>()
            .Map(destination => destination.VolunteerName, source => source.Volunteer.User.FullName)
            .Map(destination => destination.CharityName, source => source.Charity.User.FullName)
            .Map(destination => destination.Notes, source => source.Notes ?? string.Empty)
            .Map(destination => destination.Duration,
                source => source.CheckOutTime.HasValue
                    ? source.CheckOutTime.Value - source.CheckInTime
                    : (TimeSpan?)null)
            .Map(destination => destination.IsActive, source => source.CheckOutTime == null)
            .Map(destination => destination.Status, source => source.CheckOutTime == null ? "Active" : "Completed")
            .Map(destination => destination.Verification, source => source.VerificationStatus.ToString())
            .Map(destination => destination.ProofImageUrls,
                source => source.Proofs.Select(proof => proof.ImageUrl).ToList());
    }
}
