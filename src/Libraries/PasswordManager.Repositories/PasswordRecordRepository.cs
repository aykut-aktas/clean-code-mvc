using PasswordManager.Domain.Entities;
using SqlSugar;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PasswordManager.Repositories
{
    public class PasswordRecordRepository : GenericRepository<PasswordRecord>, IPasswordRecordRepository
    {
        public IEnumerable<PasswordRecord> GetByUserId(int userId)
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                return db.Queryable<PasswordRecord>()
                    .Where(p => p.UserId == userId && p.IsActive)
                    .ToList()
                    .OrderByDescending(x=> x.ModifiedDate)
                    .ToList();
            }
        }

        public IEnumerable<PasswordRecord> Search(int userId, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetByUserId(userId);

            using (var db = DbFactory.GetSqlSugarClient())
            {
                return db.Queryable<PasswordRecord>()
                    .Where(p => p.UserId == userId && p.IsActive &&
                               (p.Title.Contains(searchTerm) ||
                                p.Url.Contains(searchTerm) ||
                                p.Category.Contains(searchTerm) ||
                                p.Username.Contains(searchTerm) ||
                                p.Notes.Contains(searchTerm)))
                    .ToList()
                    .OrderByDescending(x => x.ModifiedDate)
                    .ToList();
            }
        }

        public IEnumerable<string> GetPasswordCategoriesByUserId(int userId)
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                return db.Queryable<PasswordRecord>()
                    .Where(p => p.UserId == userId && p.IsActive)
                    .Select(p => p.Category)
                    .ToList()
                    .Distinct()
                    .ToList();
            }
        }

        public IEnumerable<PasswordRecord> GetByCategory(int userId, string category)
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                return db.Queryable<PasswordRecord>()
                    .Where(p => p.UserId == userId && p.IsActive && p.Category == category)
                    .ToList()
                    .OrderByDescending(x => x.ModifiedDate)
                    .ToList();
            }
        }

        public bool ExistsByUrl(int userId, string url)
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                return db.Queryable<PasswordRecord>()
                    .Any(p => p.UserId == userId && p.IsActive && p.Url == url);
            }
        }

        public bool ExistsByTitle(int userId, string title)
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                return db.Queryable<PasswordRecord>()
                    .Any(p => p.UserId == userId && p.IsActive && p.Title == title);
            }
        }

        public IEnumerable<PasswordRecord> GetRecentRecords(int userId, int limit = 10)
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                return db.Queryable<PasswordRecord>()
                    .Where(p => p.UserId == userId && p.IsActive)
                    .Take(limit)
                    .ToList()
                    .OrderByDescending(x => x.ModifiedDate)
                    .ToList();
            }
        }
    }
}