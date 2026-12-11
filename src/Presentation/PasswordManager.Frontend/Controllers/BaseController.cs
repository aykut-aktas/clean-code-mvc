using PasswordManager.Domain.Entities;
using System.Linq;
using System.Web.Mvc;

namespace PasswordManager.Frontend.Controllers
{
    public class BaseController : Controller
    {
        protected User CurrentUser => Session["user_account"] as User;

        protected int CurrentUserId => CurrentUser?.Id ?? 0;

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["user_account"] == null &&
                !filterContext.ActionDescriptor.GetCustomAttributes(typeof(AllowAnonymousAttribute), true).Any())
            {
                filterContext.Result = RedirectToAction("Login", "Account");
                return;
            }

            ViewBag.CurrentUser = CurrentUser;
            base.OnActionExecuting(filterContext);
        }
    }
}