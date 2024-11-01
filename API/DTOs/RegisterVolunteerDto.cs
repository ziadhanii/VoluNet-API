using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace API.DTOs
{
    /// <summary>
    /// registering a new volunteer.
    /// </summary>
    public class RegisterVolunteerDto
    {
        /// <summary>
        /// The username of the volunteer. This field is required.
        /// </summary>
        [Required(ErrorMessage = "Username is required.")]
        [SwaggerSchema("The username of the volunteer.")]
        public string UserName { get; set; }

        /// <summary>
        /// The email address of the volunteer. Must be in a valid email format. This field is required.
        /// </summary>
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [SwaggerSchema("The email address of the volunteer.")]
        public string Email { get; set; }

        /// <summary>
        /// The password for the volunteer account. This field is required and must be at least 6 characters long.
        /// </summary>
        [Required(ErrorMessage = "Password is required.")]
        [RegularExpression(@"^.{6,}$", ErrorMessage = "Password must be at least 6 characters long.")]
        [SwaggerSchema("The password for the volunteer account, must be at least 6 characters long.")]
        public string Password { get; set; }

        /// <summary>
        /// Confirmation of the password. Must match the Password field. This field is required.
        /// </summary>
        [Required(ErrorMessage = "Password confirmation is required.")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [SwaggerSchema("Confirmation of the password.")]
        public string ConfirmPassword { get; set; }

        /// <summary>
        /// The phone number of the volunteer. This field is required.
        /// </summary>
        [Required(ErrorMessage = "Phone number is required.")]
        [SwaggerSchema("The phone number of the volunteer.")]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Indicates whether the volunteer has accepted the terms and conditions. This field is required.
        /// </summary>
        [Required(ErrorMessage = "Acceptance of terms is required.")]
        [SwaggerSchema("Indicates whether the volunteer has accepted the terms and conditions.")]
        public bool HasAcceptedTerms { get; set; } = false;
    }
}
