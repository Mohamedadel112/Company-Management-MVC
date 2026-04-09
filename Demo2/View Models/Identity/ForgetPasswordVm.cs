using System.ComponentModel.DataAnnotations;

namespace Presentation_Layer.View_Models.Identity
{
    public class ForgetPasswordVm
    {
        [Required(ErrorMessage = ("The Email Is Required"))]
        [EmailAddress(ErrorMessage = ("Invalid Email"))]
        public string Email { get; set; }
    }
}
