using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Core.Models.Auth;

/// <summary>
/// Represents the profile information of a user.
/// </summary>
public class ProfileInfo
{
    /// <summary>
    /// Gets or sets the full name of the user.
    /// </summary>

    public string? FullName { get; set; }

    /// <summary>
    /// Gets or sets the email address of the user.
    /// </summary>

    [EmailAddress(ErrorMessage = "Invalid email address format.")]
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the username of the user.
    /// </summary>

    public string? UserName { get; set; }

    /// <summary>
    /// Gets or sets the phone number of the user.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the address of the user.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets the description of the user.
    /// </summary>
    public string? Description { get; set; }
}