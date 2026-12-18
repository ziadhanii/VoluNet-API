namespace Core.DTOs.Enums;

public class AllEnumsResponse
{
    public List<EnumValueResponse> Gender { get; set; } = new();
    public List<EnumValueResponse> Interests { get; set; } = new();
    public List<EnumValueResponse> Skills { get; set; } = new();
    public List<EnumValueResponse> Education { get; set; } = new();
    public List<EnumValueResponse> Governorates { get; set; } = new();
    public List<EnumValueResponse> Categories { get; set; } = new();
}
