using Data.Entities;
using Data.Repos.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Services.Exeptions;
using Services.Services.Contracts;
using Services.ViewModels;
using Services.ViewModels.AuthVMs;
using Services.ViewModels.UserVMs;
using System.Net.Mail;
using System.Security.Claims;

namespace Services.Services
{
    internal class AuthService : IAuthService, IUserClaimsPrincipalFactory<User>
    {
        private readonly UserManager<User> _userManager;
        private readonly IUserRepo _userRepo;
        private readonly IEmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<User> userManager,
            IUserRepo userRepo,
            IEmailService emailService,
            IHttpContextAccessor httpContextAccessor,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _userRepo = userRepo;
            _emailService = emailService;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task<UserGetVM> GetCurrentUser()
        {
            var userId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new EntityNotFoundExeption(nameof(User), null);

            var user = await _userManager.FindByIdAsync(userId)
                ?? throw new EntityNotFoundExeption(nameof(User), userId);

            return user.Map();
        }

        public async Task<IEnumerable<UserGetVM>> GetUsers(CancellationToken cancellationToken)
        {
            var users = await _userRepo.GetAll(cancellationToken);

            return users.Select(u => u.Map());
        }

        public async Task<ResultVM> AddUser(UserPostVM userVM)
        {
            if (await _userManager.FindByEmailAsync(userVM.Email) is not null)
            {
                return new("UserPost.Email", "Пользователь с таким email уже добавлен");
            }

            var user = new User
            {
                UserName = userVM.UserName,
                Email = userVM.Email,
            };

            var createResult = await _userManager.CreateAsync(user);

            return createResult.ToResultVM();
        }

        public async Task<ResultVM> DeleteUser(int userId)
        {
            var currentUser = await GetCurrentUser();
            if (currentUser.Id == userId)
            {
                return new("Нельзя удалить самого себя");
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null)
            {
                return new("Пользователь уже удалён");
            }

            var deleteResult = await _userManager.DeleteAsync(user);

            return deleteResult.ToResultVM();
        }

        public async Task<ResultVM> Login(LoginPostVM loginVM)
        {
            var user = await _userManager.FindByNameAsync(loginVM.UserName)
                ?? await _userManager.FindByEmailAsync(loginVM.UserName);

            if (user is null || !await _userManager.CheckPasswordAsync(user, loginVM.Password))
            {
                return new("LoginPost.Password", "Неправильный никнейм, email или пароль");
            }

            var principal = await CreateAsync(user);

            await _httpContextAccessor.HttpContext.SignInAsync(principal);

            return new();
        }

        public async Task<ResultVM<ClaimsPrincipal>> GetBkspIdPrincipal(ClaimsPrincipal bkspIdPrincipal, CancellationToken cancellationToken)
        {
            var bkspId = bkspIdPrincipal.FindFirstValue("sub");

            var user = await _userRepo.FindByBkspId(bkspId, cancellationToken);
            if (user is not null)
            {
                return new(await CreateAsync(user));
            }

            // An unverified email must not give access to the account of its owner.
            var isEmailVerified = bool.TryParse(bkspIdPrincipal.FindFirstValue("email_verified"), out var verified) && verified;
            var email = isEmailVerified ? bkspIdPrincipal.FindFirstValue("email") : null;

            user = email is not null ? await _userManager.FindByEmailAsync(email) : null;

            IdentityResult saveResult;
            if (user is not null)
            {
                user.BkspId = bkspId;
                saveResult = await _userManager.UpdateAsync(user);
            }
            else
            {
                user = new User
                {
                    UserName = bkspIdPrincipal.FindFirstValue("username"),
                    Email = email,
                    BkspId = bkspId,
                };
                saveResult = await _userManager.CreateAsync(user);
            }

            if (!saveResult.Succeeded)
            {
                return new(saveResult.ToResultVM().ErrorMessage);
            }

            return new(await CreateAsync(user));
        }

        /// <summary>
        /// Sends a link for the first login or a forgotten password
        /// </summary>
        /// <param name="createLink">Creates an absolute link from user id and token</param>
        public async Task<ResultVM> SendPasswordLink(PasswordLinkPostVM passwordLinkVM, Func<int, string, string> createLink, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(passwordLinkVM.Email);

            // The same answer as for a known email, so the form doesn't reveal who has an account.
            if (user is null) return new();

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            try
            {
                await _emailService.Send(user.Email, "Пароль для Family Book Store", $"""
                    Здравствуйте, {user.UserName}!

                    Чтобы задать пароль, откройте ссылку. Она действует один час:
                    {createLink(user.Id, token)}

                    Если вы не запрашивали ссылку, ничего делать не нужно.
                    """, cancellationToken);
            }
            catch (SmtpException ex)
            {
                _logger.LogError(ex, "Can't send the password link to user {UserId}", user.Id);

                return new("Не удалось отправить письмо, попробуйте позже");
            }

            return new();
        }

        public async Task<ResultVM> SetPassword(SetPasswordPostVM setPasswordVM)
        {
            var user = await _userManager.FindByIdAsync(setPasswordVM.UserId.ToString());
            if (user is null)
            {
                return new("Ссылка недействительна или устарела, запросите новую");
            }

            var resetResult = await _userManager.ResetPasswordAsync(user, setPasswordVM.Token, setPasswordVM.Password);

            return resetResult.ToResultVM();
        }

        public async Task Logout()
        {
            await _httpContextAccessor.HttpContext.SignOutAsync();
        }

        public Task<ClaimsPrincipal> CreateAsync(User user)
        {
            Claim[] claims =
            [
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName),
                new(ClaimTypes.AuthenticationMethod, "pwd"),
            ];

            var identity = new ClaimsIdentity(claims, "BasicAuth");

            var principal = new ClaimsPrincipal(identity);

            return Task.FromResult(principal);
        }
    }
}
