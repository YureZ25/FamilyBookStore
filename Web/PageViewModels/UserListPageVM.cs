using Services.ViewModels;
using Services.ViewModels.UserVMs;

namespace Web.PageViewModels
{
    public class UserListPageVM
    {
        public IEnumerable<UserGetVM> Users { get; set; }

        public UserPostVM UserPost { get; set; }

        public UserListPageVM()
        {

        }

        public UserListPageVM(IEnumerable<UserGetVM> users, UserPostVM userPost = null)
        {
            Users = users;
            UserPost = userPost;
        }
    }
}
