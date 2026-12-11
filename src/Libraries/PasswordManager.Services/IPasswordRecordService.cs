using System.Collections.Generic;
using PasswordManager.Domain.Entities;

namespace PasswordManager.Services
{
    public interface IPasswordRecordService : IService<PasswordRecord>
    {
        IEnumerable<PasswordRecord> GetByUserId(int userId);
        IEnumerable<PasswordRecord> Search(int userId, string searchTerm);
        IEnumerable<string> GetPasswordCategoriesByUserId(int userId);
        IEnumerable<PasswordRecord> GetByCategory(int userId, string category);
        bool ExistsByUrl(int userId, string url);
        bool ExistsByTitle(int userId, string title);
        IEnumerable<PasswordRecord> GetRecentRecords(int userId, int limit = 10);
        PasswordRecord CreatePasswordRecord(PasswordRecord record, string plainPassword);
        bool UpdatePasswordRecord(PasswordRecord record, string plainPassword);
        string GetDecryptedPassword(int recordId, int userId);
        int GetRecordCountByUser(int userId);
        Dictionary<string, int> GetRecordCountByCategory(int userId);
        string CheckPasswordStrength(string password);
        string GenerateRandomPassword(int length = 12, bool includeNumbers = true, bool includeSpecialChars = true);
    }
}