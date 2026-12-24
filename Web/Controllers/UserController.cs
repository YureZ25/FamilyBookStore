using Microsoft.AspNetCore.Mvc;
using Services.Services.Contracts;
using Services.ViewModels.UserVMs;
using Web.PageViewModels;

namespace Web.Controllers
{
    public class UserController : BaseController
    {
        private readonly IAuthService _authService;

        public UserController(IAuthService authService)
        {
            _authService = authService;
        }

        [TempData]
        public string AddedUserName { get; set; }

        [HttpGet]
        public Task<IActionResult> UserList(CancellationToken cancellationToken)
        {
            return UserListView(null, cancellationToken);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser([FromForm(Name = nameof(UserListPageVM.UserPost))] UserPostVM userVM, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return await UserListView(userVM, cancellationToken);
            }

            return await Result(await _authService.AddUser(userVM),
                () =>
                {
                    AddedUserName = userVM.UserName;

                    return Task.FromResult<IActionResult>(RedirectToAction(nameof(UserList)));
                },
                () => UserListView(userVM, cancellationToken));
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUser([FromForm] int id, CancellationToken cancellationToken)
        {
            return await Result(await _authService.DeleteUser(id),
                () => Task.FromResult<IActionResult>(RedirectToAction(nameof(UserList))),
                () => UserListView(null, cancellationToken));
        }

        private async Task<IActionResult> UserListView(UserPostVM userVM, CancellationToken cancellationToken)
        {
            return View(nameof(UserList), new UserListPageVM(await _authService.GetUsers(cancellationToken), userVM));
        }
    }
}
