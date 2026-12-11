using PasswordManager.AutoMapperConfig;
using PasswordManager.Domain.Entities;
using PasswordManager.Frontend.Filters;
using PasswordManager.Services;
using PasswordManager.ViewModel.PasswordRecord;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace PasswordManager.Frontend.Controllers
{
    [CustomAuthorize]
    public class PasswordRecordController : Controller
    {
        private readonly IPasswordRecordService _passwordRecordService;
        private readonly IUserService _userService;

        public PasswordRecordController(IPasswordRecordService passwordRecordService, IUserService userService)
        {
            _passwordRecordService = passwordRecordService;
            _userService = userService;
        }

        public ActionResult Edit(int id)
        {
            var currentUser = Session["user_account"] as User;
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var record = _passwordRecordService.FindById(id);
            if (record == null || record.UserId != currentUser.Id)
                return HttpNotFound();

            var model = record.ToModel();
            model.AvailableCategories = _passwordRecordService.GetPasswordCategoriesByUserId(currentUser.Id).ToList();

            // Şifreyi decrypt et
            model.Password = _passwordRecordService.GetDecryptedPassword(id, currentUser.Id);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PasswordRecordViewModel model)
        {
            var currentUser = Session["user_account"] as User;
            if (currentUser == null) return RedirectToAction("Login", "Account");

            // DÜZELTME: Password validation'ını manuel olarak kaldır
            ModelState.Remove("Password");

            if (ModelState.IsValid)
            {
                try
                {
                    var existingRecord = _passwordRecordService.FindById(model.Id);
                    if (existingRecord == null || existingRecord.UserId != currentUser.Id)
                        return HttpNotFound();

                    // Başlık değiştiyse ve başka kayıtta varsa kontrol et
                    if (existingRecord.Title != model.Title &&
                        _passwordRecordService.ExistsByTitle(currentUser.Id, model.Title))
                    {
                        ModelState.AddModelError("Title", "Bu başlıkta zaten bir kayıt mevcut");
                    }
                    else
                    {
                        // Entity'yi güncelle
                        existingRecord.Title = model.Title;
                        existingRecord.Url = model.Url;
                        existingRecord.Category = model.Category;
                        existingRecord.Username = model.Username;
                        existingRecord.Notes = model.Notes;
                        existingRecord.ModifiedDate = DateTime.Now;

                        // Şifre değiştiyse encrypt et ve güncelle
                        if (!string.IsNullOrEmpty(model.Password))
                        {
                            existingRecord.EncryptedPassword = Core.Security.Encryptor.AesEncrypt(model.Password);
                        }

                        var result = _passwordRecordService.Update(existingRecord);
                        if (result)
                        {
                            TempData["SuccessMessage"] = "Şifre kaydı başarıyla güncellendi.";
                            return RedirectToAction("Details", new { id = model.Id });
                        }
                        else
                        {
                            ModelState.AddModelError("", "Güncelleme sırasında bir hata oluştu.");
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError("", "Bir hata oluştu: " + ex.Message);
                }
            }

            model.AvailableCategories = _passwordRecordService.GetPasswordCategoriesByUserId(currentUser.Id).ToList();
            return View(model);
        }

        public ActionResult Details(int id)
        {
            var currentUser = Session["user_account"] as User;
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var record = _passwordRecordService.FindById(id);
            if (record == null || record.UserId != currentUser.Id)
                return HttpNotFound();

            var model = record.ToModel();

            model.PasswordStrength = _passwordRecordService.CheckPasswordStrength(model.Password);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var currentUser = Session["user_account"] as User;
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var record = _passwordRecordService.FindById(id);
            if (record == null || record.UserId != currentUser.Id)
                return HttpNotFound();

            // Soft delete - IsActive false yap
            record.IsActive = false;
            record.ModifiedDate = DateTime.Now;

            var result = _passwordRecordService.Update(record);

            if (result)
            {
                TempData["SuccessMessage"] = "Şifre kaydı başarıyla silindi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Silme işlemi sırasında bir hata oluştu.";
            }

            return RedirectToAction("Index", "Home");
        }

        public ActionResult Create()
        {
            var currentUser = Session["user_account"] as User;
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var model = new PasswordRecordViewModel
            {
                AvailableCategories = _passwordRecordService.GetPasswordCategoriesByUserId(currentUser.Id).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PasswordRecordViewModel model)
        {
            var currentUser = Session["user_account"] as User;
            if (currentUser == null) return RedirectToAction("Login", "Account");

            // Manuel kategori kontrolü
            if (string.IsNullOrEmpty(model.Category))
            {
                ModelState.AddModelError("Category", "Kategori gereklidir");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Başlık kontrolü
                    if (_passwordRecordService.ExistsByTitle(currentUser.Id, model.Title))
                    {
                        ModelState.AddModelError("Title", "Bu başlıkta zaten bir kayıt mevcut");
                    }
                    else
                    {
                        var record = model.ToEntity();
                        record.UserId = currentUser.Id;
                        record.CreatedDate = DateTime.Now;
                        record.ModifiedDate = DateTime.Now;
                        record.IsActive = true;

                        // Şifreyi encrypt et
                        record.EncryptedPassword = PasswordManager.Core.Security.Encryptor.AesEncrypt(model.Password);

                        // GenericRepository.Insert kullanarak kaydet
                        var result = _passwordRecordService.Insert(record);

                        if (result > 0)
                        {
                            TempData["SuccessMessage"] = "Şifre kaydı başarıyla oluşturuldu.";
                            return RedirectToAction("Index", "Home");
                        }
                        else
                        {
                            ModelState.AddModelError("", "Şifre kaydı oluşturulurken bir hata oluştu.");
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError("", "Bir hata oluştu: " + ex.Message);
                }
            }

            // Hata durumunda kategorileri tekrar yükle
            model.AvailableCategories = _passwordRecordService.GetPasswordCategoriesByUserId(currentUser.Id).ToList();
            return View(model);
        }

        [HttpPost]
        public JsonResult CheckPasswordStrength(string password)
        {
            try
            {
                var strength = _passwordRecordService.CheckPasswordStrength(password);
                return Json(new { strength });
            }
            catch (Exception ex)
            {
                return Json(new { strength = "Belirsiz" });
            }
        }

        [HttpPost]
        public JsonResult GeneratePassword(int length = 12, bool includeNumbers = true, bool includeSpecialChars = true)
        {
            var password = _passwordRecordService.GenerateRandomPassword(length, includeNumbers, includeSpecialChars);
            var strength = _passwordRecordService.CheckPasswordStrength(password);

            return Json(new
            {
                password = password,
                strength = strength
            });
        }

        private int GetCurrentUserId()
        {
            var user = _userService.FindByLoginName(User.Identity.Name);
            return user?.Id ?? 0;
        }
    }
}