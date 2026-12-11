using PasswordManager.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PasswordManager.Repositories
{
    public interface IPasswordRecordRepository : IRepository<PasswordRecord>
    {
        IEnumerable<PasswordRecord> GetByUserId(int userId);
        IEnumerable<PasswordRecord> Search(int userId, string searchTerm);
        IEnumerable<string> GetPasswordCategoriesByUserId(int userId);
        IEnumerable<PasswordRecord> GetByCategory(int userId, string category);
        bool ExistsByUrl(int userId, string url);
        bool ExistsByTitle(int userId, string title);
        IEnumerable<PasswordRecord> GetRecentRecords(int userId, int limit = 10);
    }
}
