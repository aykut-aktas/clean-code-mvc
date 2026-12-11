using PasswordManager.Core.Security;
using PasswordManager.Domain.Entities;
using PasswordManager.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PasswordManager.Services
{
    public class PasswordRecordService : GenericService<PasswordRecord>, IPasswordRecordService
    {
        private readonly IPasswordRecordRepository _repository;

        public PasswordRecordService(IPasswordRecordRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public IEnumerable<PasswordRecord> GetByUserId(int userId)
        {
            return _repository.GetByUserId(userId);
        }

        public IEnumerable<PasswordRecord> Search(int userId, string searchTerm)
        {
            return _repository.Search(userId, searchTerm);
        }

        public IEnumerable<string> GetPasswordCategoriesByUserId(int userId)
        {
            return _repository.GetPasswordCategoriesByUserId(userId);
        }

        public IEnumerable<PasswordRecord> GetByCategory(int userId, string category)
        {
            return _repository.GetByCategory(userId, category);
        }

        public bool ExistsByUrl(int userId, string url)
        {
            return _repository.ExistsByUrl(userId, url);
        }

        public bool ExistsByTitle(int userId, string title)
        {
            return _repository.ExistsByTitle(userId, title);
        }

        public IEnumerable<PasswordRecord> GetRecentRecords(int userId, int limit = 10)
        {
            return _repository.GetRecentRecords(userId, limit);
        }

        public PasswordRecord CreatePasswordRecord(PasswordRecord record, string plainPassword)
        {
            // Şifreyi encrypt et
            record.EncryptedPassword = Encryptor.AesEncrypt(plainPassword);
            record.CreatedDate = DateTime.Now;
            record.ModifiedDate = DateTime.Now;
            record.IsActive = true;

            // Kaydı oluştur
            var id = _repository.Insert(record);
            record.Id = (int)id;

            return record;
        }

        public bool UpdatePasswordRecord(PasswordRecord record, string plainPassword)
        {
            // Şifre değiştiyse encrypt et
            if (!string.IsNullOrEmpty(plainPassword))
            {
                record.EncryptedPassword = Encryptor.AesEncrypt(plainPassword);
            }

            record.ModifiedDate = DateTime.Now;

            return _repository.Update(record);
        }

        public string GetDecryptedPassword(int recordId, int userId)
        {
            var record = _repository.FindById(recordId);

            // Kayıt kullanıcıya ait mi kontrol et
            if (record == null || record.UserId != userId)
            {
                return string.Empty;
            }

            // Şifreyi decrypt et
            return Encryptor.AesDecrypt(record.EncryptedPassword);
        }

        public int GetRecordCountByUser(int userId)
        {
            var records = _repository.GetByUserId(userId);
            return records?.Count() ?? 0;
        }

        /// <summary>
        /// Get Record Count By Category
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Dictionary<string, int> GetRecordCountByCategory(int userId)
        {
            var records = _repository.GetByUserId(userId);
            var categoryCounts = new Dictionary<string, int>();

            if (records != null)
            {
                var grouped = records.GroupBy(r => r.Category)
                                    .Select(g => new { Category = g.Key, Count = g.Count() });

                foreach (var group in grouped)
                {
                    categoryCounts[group.Category] = group.Count;
                }
            }

            return categoryCounts;
        }

        /// <summary>
        /// Check power of password strength
        /// </summary>
        public string CheckPasswordStrength(string password)
        {
            if (string.IsNullOrEmpty(password)) return "Zayıf";

            var score = 0;
            if (password.Length >= 8) score++;
            if (password.Length >= 12) score++;
            if (password.Any(char.IsLower)) score++;
            if (password.Any(char.IsUpper)) score++;
            if (password.Any(char.IsDigit)) score++;
            if (password.Any(ch => !char.IsLetterOrDigit(ch))) score++;

            if (score <= 2) return "Zayıf";
            if (score == 3 || score == 4) return "Orta";
            return "Güçlü";
        }

        /// <summary>
        /// Rastgele şifre oluşturur
        /// </summary>
        public string GenerateRandomPassword(int length = 12, bool includeNumbers = true, bool includeSpecialChars = true)
        {
            return Encryptor.GenerateSecurePassword(length);
        }
    }
}