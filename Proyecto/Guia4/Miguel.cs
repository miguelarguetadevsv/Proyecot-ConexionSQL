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

namespace Guia4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

                                    //Servidor de base de datos, nombre de la base de datos, seguridad integrada
        static string CadenaConex = "server = PC-GAMERTT; database =  InventarioAutomovil01; integrated security = true";
        SqlConnection conexion = new SqlConnection(CadenaConex);

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(CadenaConex))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Usuarios", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt; 
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //
        }

        private void buttonMDatos_Click(object sender, EventArgs e)
        {
                using (SqlConnection con = new SqlConnection(CadenaConex))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Usuarios", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(CadenaConex))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Usuarios (Nombre_Usuario, Contraseña, Rol) VALUES (@Nombre, @Contraseña, @Rol)", con);
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@Contraseña", txtContraseña.Text);
                cmd.Parameters.AddWithValue("@Rol", txtRol.Text);
                cmd.Parameters.AddWithValue("@ID", txtID.Text);
                cmd.ExecuteNonQuery();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonEliminar_Click(object sender, EventArgs e)
        {
            string usuarioID = txtID.Text;
            using (SqlConnection con = new SqlConnection(CadenaConex))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Usuarios WHERE ID_Usuario = @ID", con);
                cmd.Parameters.AddWithValue("@ID", usuarioID);
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        private void buttonActualizar_Click(object sender, EventArgs e)
        {
            string usuarioID = txtID.Text;
            using (SqlConnection con = new SqlConnection(CadenaConex))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Usuarios SET Nombre_Usuario = @Nombre, Contraseña = @Contraseña, Rol = @Rol WHERE ID_Usuario = @ID", con);
                cmd.Parameters.AddWithValue("@ID", usuarioID);
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@Contraseña", txtContraseña.Text);
                cmd.Parameters.AddWithValue("@Rol", txtRol.Text);
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }
    }
    }
