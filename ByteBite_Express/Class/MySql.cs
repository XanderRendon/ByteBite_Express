using MySql.Data.MySqlClient;

namespace ByteBite_Express
{
    public static class DatabaseHelper
    {
        private const string ConnectionString =
            "Server=localhost;Port=3306;Database=counterflow;Uid=root;Pwd=IMGODasdf1234_15;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}