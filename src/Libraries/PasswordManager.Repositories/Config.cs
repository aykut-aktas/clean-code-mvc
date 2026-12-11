using System.Configuration;

namespace PasswordManager.Repositories
{
    public static class Config
    {
        private static readonly string _connectionString =ConfigurationManager.ConnectionStrings["PasswordManagerSQLDb"].ConnectionString;
        public static string ConnectionString
        {
            get { return _connectionString; }   
        }
    }
}
