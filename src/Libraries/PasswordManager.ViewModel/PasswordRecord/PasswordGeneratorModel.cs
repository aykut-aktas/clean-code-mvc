using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.ViewModel.PasswordRecord
{
    public class PasswordGeneratorModel
    {
        [Display(Name = "Şifre Uzunluğu")]
        [Range(6, 50, ErrorMessage = "Şifre uzunluğu 6-50 karakter arasında olmalıdır")]
        public int Length { get; set; } = 12;

        [Display(Name = "Büyük Harf İçersin")]
        public bool IncludeUppercase { get; set; } = true;

        [Display(Name = "Küçük Harf İçersin")]
        public bool IncludeLowercase { get; set; } = true;

        [Display(Name = "Rakam İçersin")]
        public bool IncludeNumbers { get; set; } = true;

        [Display(Name = "Özel Karakter İçersin")]
        public bool IncludeSpecialChars { get; set; } = true;

        [Display(Name = "Oluşturulan Şifre")]
        public string GeneratedPassword { get; set; }
    }
}
