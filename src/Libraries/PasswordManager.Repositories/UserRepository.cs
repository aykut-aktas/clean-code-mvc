using PasswordManager.Core.Security;
using PasswordManager.Domain.Entities;
using System.Collections.Generic;

namespace PasswordManager.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public User GetByLoginName(string loginName)
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                return db.Queryable<User>()
                    .Where(u => u.LoginName == loginName && u.Status == 1)
                    .First();
            }
        }

        public User GetByEmail(string email)
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                return db.Queryable<User>()
                    .Where(u => u.EmailAddress == email && u.Status == 1)
                    .First();
            }
        }

        public bool LoginNameExists(string loginName)
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                return db.Queryable<User>()
                    .Any(u => u.LoginName == loginName);
            }
        }

        public bool EmailExists(string email)
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                return db.Queryable<User>()
                    .Any(u => u.EmailAddress == email);
            }
        }

        public User ValidateUser(string loginName, string password)
        {
            var user = GetByLoginName(loginName);
            if (user != null && Encryptor.VerifyPassword(password, user.Password))
            {
                return user;
            }
            return null;
        }

        public bool UpdateLoginStats(int userId, string ipAddress)
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                var user = db.Queryable<User>()
                    .Where(u => u.Id == userId)
                    .First();

                if (user != null)
                {
                    user.LoginCount++;
                    user.LatestLoginDate = System.DateTime.Now;
                    user.LatestLoginIp = ipAddress;

                    return db.Updateable(user).ExecuteCommand() > 0;
                }
                return false;
            }
        }

        public IEnumerable<User> GetActiveUsers()
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                return db.Queryable<User>()
                    .Where(u => u.Status == 1)
                    .OrderBy(u => u.RealName)
                    .ToList();
            }
        }

        public List<string> GetDistinctUserCategories(int userId)
        {
            using (var db = DbFactory.GetSqlSugarClient())
            {
                // SQL'de DISTINCT yapmak için GroupBy kullanımı
                var categories = db.Queryable<PasswordRecord>()
                    .Where(p => p.UserId == userId && p.IsActive)
                    .GroupBy(p => p.Category)
                    .Select(p => p.Category)
                    .ToList();

                return categories;
            }
        }
    }
}