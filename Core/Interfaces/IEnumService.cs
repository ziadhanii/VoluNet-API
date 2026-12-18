using Core.DTOs.Enums;

using Core.DTOs.Enums;
namespace Core.Interfaces;

public interface IEnumService
{
    List<EnumValueResponse> GetGenderTypes();
    List<EnumValueResponse> GetInterestTypes();
    List<EnumValueResponse> GetSkillTypes();
    List<EnumValueResponse> GetEducationTypes();
    List<EnumValueResponse> GetGovernorates();
    List<EnumValueResponse> GetCategories();
    AllEnumsResponse GetAllEnums();
}
