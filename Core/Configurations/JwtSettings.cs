namespace Core.Configurations;

public class JwtSettings
{
    public required string Key { get; init; }
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public double DurationInDays { get; init; }
    
    public double RefreshTokenDurationInDays { get; init; }
}