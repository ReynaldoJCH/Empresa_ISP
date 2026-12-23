using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;

namespace SistemaInventarioISP
{
    class Conexion
    {
        public MySqlConnection ConexionBD()
        {
            try
            {
                string cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionISP"].ConnectionString;

                MySqlConnection conexion = new MySqlConnection(cadenaConexion);
                conexion.Open();

                return conexion;
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error al conectar con la base de datos: " + ex.Message);
            }
        }
    }
}