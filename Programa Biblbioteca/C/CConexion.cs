using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programa_Biblbioteca.C
{
    internal class CConexion
    {
        private readonly string _connectionString;

        // Ajusta valores por defecto según tu servidor MySQL
        public CConexion(string server = "localhost", string database = "biblioteca", string uid = "root", string password = "", uint port = 3306, bool useSsl = false)
        {
            // Si usas MySQL 8+ y necesitas permitir la recuperación de la clave pública:
            var allowPublicKey = "AllowPublicKeyRetrieval=True;";
            var ssl = useSsl ? "SslMode=Required;" : "SslMode=None;";
            _connectionString = $"Server={server};Port={port};Database={database};Uid={uid};Pwd={password};{allowPublicKey}{ssl}";
        }

        // Obtiene una conexión nueva (no abierta)
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        // Método de prueba simple          
        public bool TestConnection(out string errorMessage)
        {
            errorMessage = null;
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    conn.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
