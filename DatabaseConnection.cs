using MySql.Data.MySqlClient;
using System;

namespace AkademineSistema.DataAccess
{
    public class DatabaseConnection
    {
        // Prisijungimo eilutė - KEISK ŠIAS REIKŠMES!
        private const string ConnectionString = "Server=localhost;Database=akademine_sistema;Uid=root;Pwd=1234";
        // KEISTI: 
        // Server = tavo serverio adresas (localhost)
        // Uid = MySQL naudotojo vardas (paprastai root)
        // Pwd = MySQL slaptažodis (jei turi)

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