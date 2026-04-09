using System.ComponentModel.DataAnnotations;

namespace Presentation_Layer.View_Models.Identity
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = ("The Email Is Required"))]
        [EmailAddress(ErrorMessage = ("Invalid Email"))]
        public string Email { get; set; }

        [Required(ErrorMessage = ("The Password Is Required"))]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
