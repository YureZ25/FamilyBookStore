using Services.ViewModels;
using Services.ViewModels.AuthVMs;
using Services.ViewModels.UserVMs;
using System.Security.Claims;

namespace Services.Services.Contracts
{
    public interface IAuthService
    {
        Task<UserGetVM> GetCurrentUser();
        Task<IEnumerable<UserGetVM>> GetUsers(CancellationToken cancellationToken);
        Task<ResultVM> AddUser(UserPostVM userVM);
        Task<ResultVM> DeleteUser(int userId);
        Task<ResultVM> Login(LoginPostVM loginVM);
        Task<ResultVM<ClaimsPrincipal>> GetBkspIdPrincipal(ClaimsPrincipal bkspIdPrincipal, CancellationToken cancellationToken);
        Task<ResultVM> SendPasswordLink(PasswordLinkPostVM passwordLinkVM, Func<int, string, string> createLink, CancellationToken cancellationToken);
        Task<ResultVM> SetPassword(SetPasswordPostVM setPasswordVM);
        Task Logout();
    }
}
