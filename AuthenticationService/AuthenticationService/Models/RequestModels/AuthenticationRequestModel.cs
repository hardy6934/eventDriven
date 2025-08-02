using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace AuthenticationService.Models.RequestModels
{
    public class AuthenticationRequestModel
    {
        [Required]
        [EmailAddress]
        [DefaultValue("qwe@gmail.com")]
        public string Email { get; set; }
        [Required]
        [MinLength(5)]

        [DefaultValue("qwe@gmail.com")]
        public string Password { get; set; }
    }
}
