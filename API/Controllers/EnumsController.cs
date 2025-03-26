namespace API.Controllers;

public class EnumsController : BaseApiController
{
    [HttpGet("gender")]
    public IActionResult GetGenderTypes()
    {
        return Ok(GetEnumValues<GenderType>());
    }

    [HttpGet("interests")]
    public IActionResult GetInterestTypes()
    {
        return Ok(GetEnumValues<InterestType>());
    }

    [HttpGet("skills")]
    public IActionResult GetSkillTypes()
    {
        return Ok(GetEnumValues<SkillType>());
    }

    [HttpGet("education")]
    public IActionResult GetEducationTypes()
    {
        return Ok(GetEnumValues<EducationType>());
    }

    [HttpGet("governorates")]
    public IActionResult GetGovernorates()
    {
        return Ok(GetEnumValues<Governorate>());
    }

    [HttpGet("categories")]
    public IActionResult GetCategories()
    {
        return Ok(GetEnumValues<CategoryTypeEnum>());
    }

    [HttpGet("all")]
    public IActionResult GetAllEnums()
    {
        var allEnums = new
        {
            Gender = GetEnumValues<GenderType>(),
            Interests = GetEnumValues<InterestType>(),
            Skills = GetEnumValues<SkillType>(),
            Education = GetEnumValues<EducationType>(),
            Governorates = GetEnumValues<Governorate>(),
            Categories = GetEnumValues<CategoryTypeEnum>()
        };

        return Ok(allEnums);
    }

    private static List<object> GetEnumValues<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T))
            .Cast<T>()
            .Select(e => new { Id = Convert.ToInt32(e), Name = e.ToString() })
            .ToList<object>();
    }
}