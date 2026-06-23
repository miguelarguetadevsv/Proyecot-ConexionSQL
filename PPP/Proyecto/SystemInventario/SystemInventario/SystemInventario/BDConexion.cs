using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SystemInventario
{
    internal class BDConexion
    {
        //Codigo para crear conexion
        public static SqlConnection ConexionGeneral()
        {
            SqlConnection conexion = new SqlConnection("Data Source=DESKTOP-FGL7JAG;Initial Catalog=INVENTARIO;Integrated Security=True");
            conexion.Open();

            return conexion;
        }

    }
}
