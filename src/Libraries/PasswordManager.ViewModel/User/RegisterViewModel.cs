using System.ComponentModel.DataAnnotations;

namespace PasswordManager.ViewModel.User
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Lütfen kullanıcı adınızı giriniz.")]
        [Display(Name = "Kullanıcı adı")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Lütfen şifrenizi giriniz.")]
        [Display(Name = "Şifre")]
        [DataType(DataType.Password), MaxLength(20, ErrorMessage = "Şifrenin maksimum uzunluğu 20 karakterdir."), MinLength(6, ErrorMessage = "Şifrenizin minimum uzunluğu 6 karakterdir.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Lütfen onay şifresini giriniz.")]
        [Display(Name = "Şifreyi Onayla")]
        [DataType(DataType.Password), Compare("Password", ErrorMessage = "İki şifre eşleşmiyor")]
        public string ConfirmPassword { get; set; }

        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        public string EmailAddress { get; set; }

        public string RealName { get; set; }
    }
}