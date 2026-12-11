using SqlSugar;
using System;

namespace PasswordManager.Domain.Entities
{
    [SugarTable("PasswordRecords")]
    public class PasswordRecord
    {
        [SugarColumn(IsIdentity = true, IsPrimaryKey = true)]
        public int Id { get; set; }

        public int UserId { get; set; } // Foreign key to Users table

        // Required fields from your specification
        public string Title { get; set; } // Kayıt tanımı
        public string Url { get; set; } // URL
        public string Category { get; set; } // Kategori
        public string Username { get; set; } // Kullanıcı Adı
        public string EncryptedPassword { get; set; } // Şifre (encrypted)

        // Additional useful fields
        public string Notes { get; set; } // Ek notlar
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsActive { get; set; }

        // For password generator features
        public int PasswordLength { get; set; }
        public bool IncludeNumbers { get; set; }
        public bool IncludeSpecialChars { get; set; }
    }
}