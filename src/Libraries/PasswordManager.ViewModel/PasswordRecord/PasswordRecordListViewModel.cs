using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.ViewModel.PasswordRecord
{
    public class PasswordRecordListViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Kayıt Tanımı")]
        public string Title { get; set; }

        [Display(Name = "URL")]
        public string Url { get; set; }

        [Display(Name = "Kategori")]
        public string Category { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        public string Username { get; set; }

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Düzenlenme Tarihi")]
        public DateTime ModifiedDate { get; set; }

        public string MaskedPassword { get; set; }
        public string SearchTerm { get; set; }
    }
}
