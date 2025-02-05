// using Core.Specifications.UsersSpecifications;
//
// namespace API.Controllers;
//
// public class UserManagementController(
//     UserManager<Volunteer> volunteerManager,
//     UserManager<Charity> charityManager,
//     IMapper mapper) : BaseApiController
// {
//     /// <summary>
//     /// Endpoint to get a list of all volunteers with pagination and sorting options.
//     /// </summary>
//     /// <param name="specParams">Parameters for filtering, sorting, and pagination.</param>
//     /// <returns>A paginated list of volunteers in DTO format.</returns>
//     [HttpGet("GetAllVolunteers")]
//     public async Task<ActionResult<Pagination<VolunteerProfileToReturnDto>>> GetAllVolunteers(
//         [FromQuery] UserSpecParams specParams)
//     {
//         try
//         {
//             var volunteersQuery = volunteerManager.Users.AsQueryable();
//
//             var totalCount = await volunteersQuery.CountAsync();
//
//             var volunteers = await volunteersQuery
//                 .Skip((specParams.PageIndex - 1) * specParams.PageSize)
//                 .Take(specParams.PageSize)
//                 .ToListAsync();
//
//             var volunteerDtos = mapper.Map<List<VolunteerProfileToReturnDto>>(volunteers);
//
//             return Ok(new Pagination<VolunteerProfileToReturnDto>(
//                 specParams.PageIndex,
//                 specParams.PageSize,
//                 totalCount,
//                 volunteerDtos
//             ));
//         }
//         catch (Exception ex)
//         {
//             return StatusCode(500,
//                 new ApiResponse(500, $"An error occurred while fetching the volunteers: {ex.Message}"));
//         }
//     }
//
//     /// <summary>
//     /// Endpoint to get a list of all charities with pagination and sorting options.
//     /// </summary>
//     /// <param name="specParams">Parameters for filtering, sorting, and pagination.</param>
//     /// <returns>A paginated list of charities in DTO format.</returns>
//     [HttpGet("GetAllCharities")]
//     public async Task<ActionResult<Pagination<CharityProfileToReturnDto>>> GetAllCharities(
//         [FromQuery] UserSpecParams specParams)
//     {
//         try
//         {
//             var charitiesQuery = charityManager.Users.AsQueryable();
//
//             var totalCount = await charitiesQuery.CountAsync();
//
//             var charities = await charitiesQuery
//                 .Skip((specParams.PageIndex - 1) * specParams.PageSize)
//                 .Take(specParams.PageSize)
//                 .ToListAsync();
//
//             var charityDtos = mapper.Map<List<CharityProfileToReturnDto>>(charities);
//
//             return Ok(new Pagination<CharityProfileToReturnDto>(
//                 specParams.PageIndex,
//                 specParams.PageSize,
//                 totalCount,
//                 charityDtos
//             ));
//         }
//         catch (Exception ex)
//         {
//             return StatusCode(500,
//                 new ApiResponse(500, $"An error occurred while fetching the charities: {ex.Message}"));
//         }
//     }
// }