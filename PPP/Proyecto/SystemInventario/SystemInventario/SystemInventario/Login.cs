using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SystemInventario
{
    public partial class Login : Form
    {
        private string connectionString = "Data Source=PC-GAMERTT;Initial Catalog=INVENTARIO01;Integrated Security=True";
        public Login()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void Btningresar_Click(object sender, EventArgs e)
        {
            using (SqlConnection conexion = BDConexion.ConexionGeneral())
            {
                String username = txtUsuario.Text;
                String password = txtcontraseña.Text;

                try
                {
                    //Insertamos un query para llamar los datos de SQL
                    String Queryinsert = ("SELECT Nombre_Usuario,Contraseña FROM Usuarios WHERE Nombre_Usuario = '" + username + "' AND Contraseña = '" + password + "'");
                    //Llamamos el query
                    SqlCommand run = new SqlCommand(Queryinsert, conexion);

                    String dato = (string)run.ExecuteScalar();

                    //Validamos campos no vacios
                    if (string.IsNullOrEmpty(dato))
                    {
                        MessageBox.Show("Datos ingresados incorrectos");
                    }
                    else
                    {
                        MessageBox.Show("Bienvenidos " + dato);
                        Menu menu = new Menu();

                        menu.Show();

                    }
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Error", ex.Message);
                }
            }
        }

        private void txtpass_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
