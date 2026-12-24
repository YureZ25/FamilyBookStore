using Services.ViewModels.AuthVMs;

namespace Web.PageViewModels
{
    public class PasswordLinkPageVM
    {
        public PasswordLinkPostVM PasswordLinkPost { get; set; }
        public bool IsSent { get; set; }

        public PasswordLinkPageVM()
        {

        }

        public PasswordLinkPageVM(PasswordLinkPostVM passwordLinkPost)
        {
            PasswordLinkPost = passwordLinkPost;
        }
    }
}
