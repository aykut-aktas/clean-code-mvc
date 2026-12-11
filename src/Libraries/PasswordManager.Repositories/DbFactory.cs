using SqlSugar;

namespace PasswordManager.Repositories
{
    /// <summary>
    /// DbFactory
    /// </summary>
    public class DbFactory
    {
        /// <summary>
        /// SqlSugarClient
        /// </summary>
        /// <returns></returns>
        public static SqlSugarClient GetSqlSugarClient()
        {
            var db = new SqlSugarClient(new ConnectionConfig()
            {
                ConnectionString = Config.ConnectionString,
                DbType = DbType.SqlServer,
                IsAutoCloseConnection = false,
                InitKeyType = InitKeyType.Attribute
            });

            return db;
        }
    }
}
