using Core.Entities;

namespace Core.Interfaces;

public interface IAuthService
{
    Task<string> CreateJwtToken(Charity charity);
    Task<string> CreateJwtToken(Volunteer volunteer);
}