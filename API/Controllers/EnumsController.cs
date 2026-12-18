using Core.DTOs.Enums;

using Core.DTOs.Enums;
namespace API.Controllers;

public class EnumsController(IEnumService enumService) : BaseApiController
{
    [HttpGet("gender")]
    public IActionResult GetGenderTypes() => Ok(enumService.GetGenderTypes());

    [HttpGet("interests")]
    public IActionResult GetInterestTypes() => Ok(enumService.GetInterestTypes());

    [HttpGet("skills")]
    public IActionResult GetSkillTypes() => Ok(enumService.GetSkillTypes());

    [HttpGet("education")]
    public IActionResult GetEducationTypes() => Ok(enumService.GetEducationTypes());

    [HttpGet("governorates")]
    public IActionResult GetGovernorates() => Ok(enumService.GetGovernorates());

    [HttpGet("categories")]
    public IActionResult GetCategories() => Ok(enumService.GetCategories());

    [HttpGet("all")]
    public IActionResult GetAllEnums() => Ok(enumService.GetAllEnums());
}
