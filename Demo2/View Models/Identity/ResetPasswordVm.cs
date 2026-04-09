using System.ComponentModel.DataAnnotations;

namespace Presentation_Layer.View_Models.Identity
{
    public class ResetPasswordVm
    {
        [Required(ErrorMessage = ("The Password Is Required"))]
        [DataType(DataType.Password)]
        public string Password { get; set; }


        [Required(ErrorMessage = ("The Confirm Password Is Required"))]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "The Password Doesn't Match")]
        public string ConfirmPassword { get; set; }
    }
}
