using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.ConexionDB
{
    public class Conexion_
    {

        private static string servidor = "LAB02-DS-EQ10";
        private static string baseDeDatos = "sistemalogin";

        public static SqlConnection Conectar()
        {
            string cadena =
                $"Data Source={servidor};" +
                $" Initial Catalog={baseDeDatos};" +
                $" Integrated Security=true;";

            SqlConnection con = new SqlConnection(cadena);
            con.Open();
            return con;
        }

    }
}
