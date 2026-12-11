using System;
using System.Web.Mvc;
using PasswordManager.Core.Security;
using PasswordManager.Domain.Entities;
using PasswordManager.Services;
using PasswordManager.ViewModel.User;

namespace PasswordManager.Frontend.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        public ActionResult Login()
        {
            return View();
        }

        public ActionResult Register()
        {
            return View();
        }

        /// <summary>
        /// Login
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, ValidateAntiForgeryToken, AllowAnonymous]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _userService.FindByLoginName(model.UserName.Trim());

            if (user == null)
            {
                ModelState.AddModelError("error_message", "Kullanıcı mevcut değil!");
                return View(model);
            }

            if (user.Password != Encryptor.Md5Hash(model.Password.Trim()))
            {
                ModelState.AddModelError("error_message", "Şifreniz hatalı, lütfen tekrar giriş yapın.");
                return View(model);
            }

            Session["user_account"] = user;

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Register
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, ValidateAntiForgeryToken, AllowAnonymous]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new User
            {
                LoginName = model.UserName,
                Password = Encryptor.Md5Hash(model.Password.Trim()),
                CreatedOn = DateTime.Now
            };

            var ret = _userService.Insert(user);

            if (ret <= 0)
            {
                ModelState.AddModelError("error_message", "Kayıt Başarısız!");
                return View(model);

            }

            return RedirectToAction("Login");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Index", "Home");
        }
    }
}