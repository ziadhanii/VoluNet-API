
using Core.Entities;

namespace Core.Models.Auth
{
    /// <summary>
    /// registering a new volunteer.
    /// </summary>
    public class RegisterVolunteerModel
    {
        /// <summary>
        /// The username of the volunteer. This field is required.
        /// </summary>
        [Required]
        [SwaggerSchema("The username of the volunteer.")]
        public string DisplayName { get; set; }

        /// <summary>
        /// The email address of the volunteer. Must be in a valid email format. This field is required.
        /// </summary>
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [SwaggerSchema("The email address of the volunteer.")]
        public string Email { get; set; }

        /// <summary>
        /// The password for the volunteer account. This field is required and must be at least 6 characters long.
        /// </summary>
        [Required]
        [RegularExpression(@"^.{6,}$", ErrorMessage = "Password must be at least 6 characters long.")]
        [SwaggerSchema("The password for the volunteer account, must be at least 6 characters long.")]
        public string Password { get; set; }

        /// <summary>
        /// Confirmation of the password. Must match the Password field. This field is required.
        /// </summary>
        [Required]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [SwaggerSchema("Confirmation of the password.")]
        public string ConfirmPassword { get; set; }

        /// <summary>
        /// The phone number of the volunteer. This field is required.
        /// </summary>
        [Required]
        [SwaggerSchema("The phone number of the volunteer.")]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Indicates whether the volunteer has accepted the terms and conditions. This field is required.
        /// </summary>
        [Required(ErrorMessage = "Acceptance of terms is required.")]
        [SwaggerSchema("Indicates whether the volunteer has accepted the terms and conditions.")]
        public bool HasAcceptedTerms { get; set; } = false;
        
        
        public DateTime? DateOfBirth { get; set; }
        public GenderType? Gender { get; set; }
        public Governorate Governorate { get; set; }
        public string? City { get; set; }
        public string? Bio { get; set; }
        public string? FacebookProfile { get; set; }
        public string? WhatsAppNumber { get; set; }
        public EducationType? Education { get; set; }
        public int? AvailableVolunteeringHours { get; set; }

        public List<InterestType>? Interests { get; set; }
        public List<SkillType>? Skills { get; set; }
    }
}