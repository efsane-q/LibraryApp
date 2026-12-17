using System.Configuration;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    internal static class DbHelper
    {
        // Bağlantı sətri UI layihəsinin App.config faylından oxunur
        public static SqlConnection GetConnection()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LibraryDB"].ConnectionString;
            return new SqlConnection(connectionString);
        }
    }
}
