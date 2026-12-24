using System.ComponentModel.DataAnnotations;

namespace Services.ViewModels.AuthVMs
{
    public class PasswordLinkPostVM
    {
        [EmailAddress(ErrorMessage = "Некорректный email")]
        [Required(ErrorMessage = "Поле 'Email' обязательно для заполнения")]
        public string Email { get; set; }
    }
}
