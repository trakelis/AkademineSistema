using MySql.Data.MySqlClient;
using System;

namespace AkademineSistema.DataAccess
{
    public class DatabaseConnection
    {
      
        private const string ConnectionString = "Server=localhost;Database=akademine_sistema;Uid=root;Pwd=1234";

        public static MySqlConnection GetConnection()
        {
            try
            {
                MySqlConnection connection = new MySqlConnection(ConnectionString);
                return connection;
            }
            catch (Exception ex)
            {
                throw new Exception("Negalima prisijungti prie duomenų bazės: " + ex.Message);
            }
        }
    }
}