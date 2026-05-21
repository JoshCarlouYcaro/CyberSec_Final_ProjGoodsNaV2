using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberSec_Final_Proj
{
    // Ginawa nating 'public' para ma-access ng Login, SignUp, at Vault forms
    public class DbConfig
    {
        // Connection string: ang "mapa" papunta sa MySQL mo sa XAMPP
        // Siguraduhin na ang database name ay 'cybersec_db' gaya ng ginawa natin sa phpMyAdmin
        private static string connString = "server=localhost;Port=3306;database=cyberseckulangforgot_db;uid=root;pwd=;";

        public static MySqlConnection GetConnection()
        {
            // Gumagawa ng bagong koneksyon gamit ang address sa itaas
            return new MySqlConnection(connString);
        }
    }
}