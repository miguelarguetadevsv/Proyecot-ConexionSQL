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
    public partial class FProveedores : Form
    {
        private string connectionString = "Data Source=DESKTOP-FGL7JAG;Initial Catalog=INVENTARIO;Integrated Security=True";
        public FProveedores()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void FProveedores_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'iNVENTARIODataSet.Proveedores' Puede moverla o quitarla según sea necesario.
            this.proveedoresTableAdapter.Fill(this.iNVENTARIODataSet.Proveedores);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgMostrar.Rows[e.RowIndex];

                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtCorreo.Text = row.Cells["Contacto"].Value.ToString();
            }
        }

        private void CargarDatos()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT * FROM Proveedores";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dtgMostrar.DataSource = dt;

                // Ocultar la columna VehiculoID
                if (dtgMostrar.Columns["ProveedorID"] != null)
                {
                    dtgMostrar.Columns["ProveedorID"].Visible = false;
                }
            }
        }
        
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Proveedores (Nombre, Contacto) VALUES (@Nombre, @Contacto)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                command.Parameters.AddWithValue("@Contacto", txtCorreo.Text);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }

            CargarDatos(); // Actualiza el DataGridView
            MessageBox.Show("Proveedor guardado correctamente.");
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNombre.Text) && dtgMostrar.CurrentRow != null)
            {
                int proveedorID = Convert.ToInt32(dtgMostrar.CurrentRow.Cells["ProveedorID"].Value);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Proveedores SET Nombre = @Nombre, Contacto = @Contacto WHERE ProveedorID = @ProveedorID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                    command.Parameters.AddWithValue("@Contacto", txtCorreo.Text);
                    command.Parameters.AddWithValue("@ProveedorID", proveedorID);

                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                }

                CargarDatos();
                MessageBox.Show("Proveedor actualizado correctamente.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dtgMostrar.CurrentRow != null)
            {
                int proveedorID = Convert.ToInt32(dtgMostrar.CurrentRow.Cells["ProveedorID"].Value);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Proveedores WHERE ProveedorID = @ProveedorID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ProveedorID", proveedorID);

                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                }

                CargarDatos();
                MessageBox.Show("Proveedor eliminado correctamente.");
            }
        }
    }
}
