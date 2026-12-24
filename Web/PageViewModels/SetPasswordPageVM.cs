using Services.ViewModels.AuthVMs;

namespace Web.PageViewModels
{
    public class SetPasswordPageVM
    {
        public SetPasswordPostVM SetPasswordPost { get; set; }

        public SetPasswordPageVM(SetPasswordPostVM setPasswordPost)
        {
            SetPasswordPost = setPasswordPost;
        }
    }
}
