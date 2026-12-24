using System.ComponentModel.DataAnnotations;

namespace Services.ViewModels.AuthVMs
{
    public class SetPasswordPostVM
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Ссылка недействительна или устарела, запросите новую")]
        public string Token { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Поле 'Пароль' обязательно для заполнения")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
        public string PasswordConfirmation { get; set; }
    }
}
