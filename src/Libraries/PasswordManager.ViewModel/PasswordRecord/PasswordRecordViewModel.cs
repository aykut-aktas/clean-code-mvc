using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PasswordManager.ViewModel.PasswordRecord
{
    public class PasswordRecordViewModel
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Kayıt tanımı gereklidir")]
        [Display(Name = "Kayıt Tanımı")]
        public string Title { get; set; }

        [Display(Name = "URL")]
        [Url(ErrorMessage = "Geçerli bir URL giriniz")]
        public string Url { get; set; }

        [Required(ErrorMessage = "Kategori gereklidir")]
        [Display(Name = "Kategori")]
        public string Category { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı gereklidir")]
        [Display(Name = "Kullanıcı Adı")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Şifre gereklidir")]
        [Display(Name = "Şifre")]
        public string Password { get; set; }

        [Display(Name = "Notlar")]
        public string Notes { get; set; }

        [Display(Name = "Şifre Uzunluğu")]
        [Range(6, 50, ErrorMessage = "Şifre uzunluğu 6-50 karakter arasında olmalıdır")]
        public int PasswordLength { get; set; } = 12;

        [Display(Name = "Rakam İçersin")]
        public bool IncludeNumbers { get; set; } = true;

        [Display(Name = "Özel Karakter İçersin")]
        public bool IncludeSpecialChars { get; set; } = true;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Düzenlenme Tarihi")]
        public DateTime ModifiedDate { get; set; }

        [Display(Name = "Durum")]
        public bool IsActive { get; set; } = true;

        public List<string> AvailableCategories { get; set; }

        public string PasswordStrength { get; set; }

        public bool ShowPassword { get; set; }

        public PasswordRecordViewModel()
        {
            AvailableCategories = new List<string>();
            PasswordLength = 12;
            IncludeNumbers = true;
            IncludeSpecialChars = true;
        }
    }
}