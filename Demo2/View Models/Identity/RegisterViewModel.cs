using System.ComponentModel.DataAnnotations;

namespace Presentation_Layer.View_Models.Identity
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage =("The First Name Is Required"))]
        public string Fname { get; set; }

        [Required(ErrorMessage = ("The Last Name Is Required"))]
        public string Lname { get; set; }

        [Required(ErrorMessage = ("The Email Is Required"))]
        [EmailAddress(ErrorMessage =("Invalid Email"))]
        public string Email { get; set; }

        [Required(ErrorMessage = ("The Password Is Required"))]
        [DataType(DataType.Password)]
        public string Password { get; set; }


        [Required(ErrorMessage = ("The Confirm Password Is Required"))]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),ErrorMessage ="The Password Doesn't Match")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "You Must Agree To The Terms & Conditions")]
        public bool IsAgree { get; set; }
    }
}
