using Core.DTOs.Enums;

using Core.DTOs.Enums;
namespace Infrastructure.Services;

public class EnumService : IEnumService
{
    public List<EnumValueResponse> GetGenderTypes() => GetEnumValues<GenderType>();

    public List<EnumValueResponse> GetInterestTypes() => GetEnumValues<InterestType>();

    public List<EnumValueResponse> GetSkillTypes() => GetEnumValues<SkillType>();

    public List<EnumValueResponse> GetEducationTypes() => GetEnumValues<EducationType>();

    public List<EnumValueResponse> GetGovernorates() => GetEnumValues<Governorate>();

    public List<EnumValueResponse> GetCategories() => GetEnumValues<CategoryTypeEnum>();

    public AllEnumsResponse GetAllEnums() => new()
    {
        Gender = GetGenderTypes(),
        Interests = GetInterestTypes(),
        Skills = GetSkillTypes(),
        Education = GetEducationTypes(),
        Governorates = GetGovernorates(),
        Categories = GetCategories()
    };

    private static List<EnumValueResponse> GetEnumValues<T>() where T : Enum
        => Enum.GetValues(typeof(T))
            .Cast<T>()
            .Select(e => new EnumValueResponse { Id = Convert.ToInt32(e), Name = e.ToString() })
            .ToList();
}
