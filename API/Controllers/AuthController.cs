using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using API.DTOs;
using API.Errors;
using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace API.Controllers;

public class AuthController(
    UserManager<Charity> charityManager,
    UserManager<Volunteer> volunteerManager,
    UserManager<Account> userManager,
    SignInManager<Account> signInManager,
    IAuthService authService)
    : BaseApiController
{

    [SwaggerOperation(Summary = "Create a new volunteer", Description = "Creates a new volunteer with the provided details.")]
    [HttpPost("register-volunteer")]
    public async Task<ActionResult<UserDto>> RegisterVolunteer(RegisterVolunteerDto model)
    {
        if (await volunteerManager.FindByEmailAsync(model.Email) != null)
            return BadRequest(new ApiValidationErrorResponse { Errors = new[] { "Email is already in use." } });

        if (!model.HasAcceptedTerms)
            return BadRequest(new ApiValidationErrorResponse
            { Errors = new[] { "You must accept the terms and conditions." } });

        var volunteer = new Volunteer
        {
            FullName = model.UserName,
            UserName = model.Email.Split('@')[0],
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            HasAcceptedTerms = model.HasAcceptedTerms
        };

        var result = await volunteerManager.CreateAsync(volunteer, model.Password);
        if (!result.Succeeded)
            return BadRequest(new ApiValidationErrorResponse
            { Errors = result.Errors.Select(e => e.Description).ToArray() });

        await volunteerManager.AddToRoleAsync(volunteer, "Volunteer");
        var token = await authService.CreateJwtToken(volunteer);
        return Ok(new UserDto
        {
            DisplayName = volunteer.FullName,
            Email = volunteer.Email,
            Token = token
        });
    }


    [HttpPost("register-charity")]
    public async Task<ActionResult<UserDto>> RegisterCharity([FromBody] RegisterCharityDto model)
    {
        if (await charityManager.FindByEmailAsync(model.Email) != null)
            return BadRequest(new ApiValidationErrorResponse { Errors = ["Email is already in use."] });

        if (!model.HasAcceptedTerms)
            return BadRequest(new ApiValidationErrorResponse
            { Errors = ["You must accept the terms and conditions."] });

        var charity = new Charity
        {
            UserName = model.Email.Split('@')[0],
            FullName = model.CharityName,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            FacebookLink = model.FacebookLink,
            InstagramLink = model.InstagramLink,
            RegistrationNumber = model.RegistrationNumber,
            WebsiteUrl = model.WebsiteUrl,
            HasAcceptedTerms = model.HasAcceptedTerms
        };

        var result = await charityManager.CreateAsync(charity, model.Password);
        if (!result.Succeeded)
            return BadRequest(new ApiValidationErrorResponse
            { Errors = result.Errors.Select(e => e.Description).ToArray() });

        await charityManager.AddToRoleAsync(charity, "Charity");
        var token = await authService.CreateJwtToken(charity);

        return Ok(new UserDto
        {
            DisplayName = charity.FullName,
            Email = charity.Email,
            Token = token
        });
    }


    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login([FromBody] LoginDto model)
    {
        var charity = await charityManager.FindByEmailAsync(model.Email);
        if (charity != null)
        {
            var result = await signInManager.CheckPasswordSignInAsync(charity, model.Password, false);
            if (!result.Succeeded)
                return Unauthorized(new ApiResponse(401, "Incorrect password for charity account."));

            var token = await authService.CreateJwtToken(charity);
            return Ok(new UserDto
            {
                DisplayName = charity.FullName,
                Email = charity.Email,
                Token = token
            });
        }

        var volunteer = await volunteerManager.FindByEmailAsync(model.Email);
        if (volunteer == null)
        {
            return Unauthorized(new ApiResponse(404, "Email not registered as charity or volunteer."));
        }

        var volunteerResult = await signInManager.CheckPasswordSignInAsync(volunteer, model.Password, false);
        if (!volunteerResult.Succeeded)
            return Unauthorized(new ApiResponse(401, "Incorrect password for volunteer account."));

        var volunteerToken = await authService.CreateJwtToken(volunteer);
        return Ok(new UserDto
        {
            DisplayName = volunteer.FullName,
            Email = volunteer.Email,
            Token = volunteerToken
        });
    }


    [Authorize]
    [HttpPost("change-password")]
    public async Task<ActionResult> ResetPassword([FromBody] ChangePasswordDto password)
    {
        // Get the current user's email from the JWT claims
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (email == null) return Unauthorized(new ApiResponse(401));

        // Find the user by email
        var user = await userManager.FindByEmailAsync(email);
        if (user == null) return NotFound(new ApiResponse(404, "User not found."));

        var result = await userManager.ChangePasswordAsync(user, password.CurrentPassword, password.NewPassword);

        if (result.Succeeded)
            return Ok(new ApiResponse(200, "Password updated successfully."));

        var errors = result.Errors.Select(e => e.Description).ToList();
        return BadRequest(new ApiResponse(400));
    }
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [Authorize]
    [HttpGet("current-user")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (email == null) return Unauthorized(new ApiResponse(401));

        var charity = await charityManager.FindByEmailAsync(email);
        if (charity != null)
        {
            var token = await authService.CreateJwtToken(charity);
            return Ok(new UserDto
            {
                DisplayName = charity.FullName,
                Email = charity.Email,
                Token = token
            });
        }

        var volunteer = await volunteerManager.FindByEmailAsync(email);
        if (volunteer != null)
        {
            var token = await authService.CreateJwtToken(volunteer);
            return Ok(new UserDto
            {
                DisplayName = volunteer.FullName,
                Email = volunteer.Email,
                Token = token
            });
        }

        return NotFound(new ApiResponse(404));
    }



    [Authorize]
    [HttpGet("secret")]
    public IActionResult GetSecret()
    {
        var token = HttpContext.Request.Headers.Authorization.ToString().Replace("Bearer ", "");
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);
        var subject = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;
        var id = jwtToken.Claims.FirstOrDefault(c => c.Type == "uid")?.Value;
        var role = jwtToken.Claims.FirstOrDefault(c => c.Type == "role")?.Value;

        return Ok($"Hello {subject} with the id of {id} and the role of {role}");
    }
}