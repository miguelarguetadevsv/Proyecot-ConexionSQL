using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemInventario
{
    internal class proVehiculo
    {
        public static int AgregarProducto(classVehiculos producto)
        {
            int retornar = 0;
            using (SqlConnection conexion = BDConexion.ConexionGeneral())
            {
                //Insertamos el query para crear un nuevo registro
                string QueryInsert = "INSERT INTO Vehiculos(VehiculoID,MarcaID,ModeloID,Año,Transmision,Precio,Color,Caracteristicas_Adicionales,ProveedorID) VALUES ('" + producto.VehiculoID + "','" + producto.MarcaID + "'," + producto.Modelo + "," + producto.Año + ",'" + producto.Estado + "'," + producto.Trasmision + "," + producto.Precio + "," + producto.Color + "," + producto.Caracteristicas_Adicionales + ")";

                SqlCommand comando = new SqlCommand(QueryInsert, conexion);

                retornar = comando.ExecuteNonQuery();
            }
            return retornar;
        }

        public static int ModificarPro(classVehiculos producto)
        {
            int resultado = 0;
            using (SqlConnection conexion = BDConexion.ConexionGeneral())
            {
                string modificProduc = "UPDATE Productos SET nombreProducto = '" + producto.VehiculoID + "','" + producto.MarcaID + "'" +
                    "," + producto.Modelo + "," + producto.Año + ",'" + producto.Estado + "'," + producto.Trasmision + "," +
                    "" + producto.Precio + "," + producto.Color + "," + producto.Caracteristicas_Adicionales + "; WHERE productoID=" + producto.VehiculoID + "";
                SqlCommand comando = new SqlCommand(modificProduc, conexion);

                resultado = comando.ExecuteNonQuery();
                conexion.Close();
            }

            return resultado;
        }

        public static int EliminarPro(int productoID)
        {
            int retorr = 0;
            using (SqlConnection conexion = BDConexion.ConexionGeneral())
            {
                string deleteQuery = ("DELETE FROM Productos WHERE productoID=" + productoID + "");
                SqlCommand comando = new SqlCommand(deleteQuery, conexion);

                retorr = comando.ExecuteNonQuery();
                conexion.Close();
            }
            return retorr;
        }
    }
}
