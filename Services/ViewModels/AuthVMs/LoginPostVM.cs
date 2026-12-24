using System.ComponentModel.DataAnnotations;

namespace Services.ViewModels.AuthVMs
{
    public class LoginPostVM
    {
        [Required(ErrorMessage = "Поле 'Никнейм или email' обязательно для заполнения")]
        public string UserName { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Поле 'Пароль' обязательно для заполнения")]
        public string Password { get; set; }
    }
}
