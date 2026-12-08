using System.ComponentModel.DataAnnotations;

namespace BSUIR_Tsepkov.UI.Models
{
    public class RegisterUserViewModel
    {
        [Required(ErrorMessage = "Укажите e-mail")]
        [EmailAddress(ErrorMessage = "Неверный формат e-mail")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите пароль")]
        [MinLength(6, ErrorMessage = "Пароль должен быть не короче 6 символов")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Повторите пароль")]
        [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
        [DataType(DataType.Password)]
        [Display(Name = "Подтверждение пароля")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "Аватар")]
        public IFormFile? Avatar { get; set; }
    }
}
