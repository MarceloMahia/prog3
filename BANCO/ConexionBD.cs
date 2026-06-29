using MySql.Data.MySqlClient;
/*Import de los drivers MySql*/
using MySqlConnection = MySql.Data.MySqlClient.MySqlConnection;
using MySqlCommand = MySql.Data.MySqlClient.MySqlCommand;
using MySqlDataReader = MySql.Data.MySqlClient.MySqlDataReader;

namespace Progra3card.Administrativo
{
    public class ConexionBD
    {
            private static string connectionString =
                    "Server=127.0.0.1;" +
                    "Port=3306;" +
                    "Database=mi_banco_db;" +
                    "Uid=root;" +
                    "Pwd=root;";
            
           MySqlConnection conn = new MySqlConnection(connectionString);
            public static MySqlConnection ObtenerConexion()
            {
                          /*Console.WriteLine("Intentando conexion...");*/

                return new MySqlConnection(connectionString);
            }
    }
}
