using MySql.Data.MySqlClient;

namespace SistemInformasiPerpustakaan.Config
{
    public static class Database
    {
        private static string connectionString =
            "Server=localhost;" +
            "Database=db_perpustakan_meldhan_rpl1;" +
            "Uid=root;" +
            "Pwd=;" +
            "Port=3306;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
