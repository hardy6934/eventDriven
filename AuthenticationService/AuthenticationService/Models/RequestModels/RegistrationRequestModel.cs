using System.ComponentModel.DataAnnotations;

namespace AuthenticationService.Models.RequestModels
{
    public class RegistrationRequestModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MinLength(5)]
        public string Password { get; set; }
        [Required]
        [Compare(nameof(Password), ErrorMessage = "Password and password confirmation must match")]
        public string PasswordConfirmation { get; set; }

    }
}
