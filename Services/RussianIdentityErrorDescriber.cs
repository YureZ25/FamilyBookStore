using Microsoft.AspNetCore.Identity;

namespace Services
{
    /// <summary>
    /// Messages for the errors that users can cause when adding a user or setting a password
    /// </summary>
    internal class RussianIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError InvalidToken()
        {
            return Error(nameof(InvalidToken), "Ссылка недействительна или устарела, запросите новую");
        }

        public override IdentityError InvalidUserName(string userName)
        {
            return Error(nameof(InvalidUserName), "Никнейм может содержать только латинские буквы, цифры и символы -._@+");
        }

        public override IdentityError DuplicateUserName(string userName)
        {
            return Error(nameof(DuplicateUserName), $"Никнейм '{userName}' уже занят");
        }

        public override IdentityError PasswordTooShort(int length)
        {
            return Error(nameof(PasswordTooShort), $"Пароль должен быть не короче {length} символов");
        }

        public override IdentityError PasswordRequiresDigit()
        {
            return Error(nameof(PasswordRequiresDigit), "Пароль должен содержать цифру");
        }

        public override IdentityError PasswordRequiresLower()
        {
            return Error(nameof(PasswordRequiresLower), "Пароль должен содержать строчную латинскую букву");
        }

        public override IdentityError PasswordRequiresNonAlphanumeric()
        {
            return Error(nameof(PasswordRequiresNonAlphanumeric), "Пароль должен содержать спецсимвол");
        }

        private static IdentityError Error(string code, string description)
        {
            return new IdentityError { Code = code, Description = description };
        }
    }
}
