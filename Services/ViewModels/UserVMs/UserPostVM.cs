using System.ComponentModel.DataAnnotations;

namespace Services.ViewModels.UserVMs
{
    public class UserPostVM
    {
        [Required(ErrorMessage = "Поле 'Никнейм' обязательно для заполнения")]
        [StringLength(128, ErrorMessage = "Никнейм должен быть не длиннее {1} символов")]
        public string UserName { get; set; }

        [EmailAddress(ErrorMessage = "Некорректный email")]
        [Required(ErrorMessage = "Поле 'Email' обязательно для заполнения")]
        [StringLength(256, ErrorMessage = "Email должен быть не длиннее {1} символов")]
        public string Email { get; set; }
    }
}
