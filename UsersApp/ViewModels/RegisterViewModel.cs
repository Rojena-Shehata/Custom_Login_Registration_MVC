using System.ComponentModel.DataAnnotations;

namespace UsersApp.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage ="Name is Required")]
        [RegularExpression(@"^[A-Za-z\s]+$",ErrorMessage ="Only letters and spaces is valid for name. " )]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage ="Userame is Required")]
        [RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Username can contain letters, numbers, underscores (_) and dashes (-) only.")]
        public string Username { get; set; } = null!;
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress]
        public string Email { get; set; }= null!;
        [Required(ErrorMessage = "Password is Required")]
        [DataType(DataType.Password)]
        [StringLength(40,MinimumLength =8,ErrorMessage ="The password length must be between 8 and 40 characters")]
        [Compare("ConfirmPassword",ErrorMessage ="Password does not match")]
        public string Password { get; set; } = null!;
        [Required(ErrorMessage = "Confirm Password is Required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
