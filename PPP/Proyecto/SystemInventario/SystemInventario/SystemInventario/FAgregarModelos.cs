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
    public partial class FAgregarModelos : Form
    {
        public FAgregarModelos()
        {
            InitializeComponent();
            rbnGuardar.CheckedChanged += new EventHandler(rbnEliminar_CheckedChanged);
            rbnEliminar.CheckedChanged += new EventHandler(rbnGuardar_CheckedChanged);
            CargarMarcas();
            CargarModelos();
        }

        private string connectionString = "Data Source=DESKTOP-FGL7JAG;Initial Catalog=INVENTARIO;Integrated Security=True";

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbmMarcas.SelectedValue is int marcaID)
            {
                CargarMarcas();
            }
        }


        private void CargarMarcas()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT MarcaID, Nombre FROM Marcas";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cbmMarcas.DataSource = dt;
                    cbmMarcas.DisplayMember = "Nombre";
                    cbmMarcas.ValueMember = "MarcaID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando marcas: " + ex.Message);
            }


        }

        private void CargarModelos()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT ModeloID, Nombre FROM Modelos";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cbmModelos.DataSource = dt;
                    cbmModelos.DisplayMember = "Nombre";
                    cbmModelos.ValueMember = "ModeloID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando modelos: " + ex.Message);
            }
        }

        private void rbnGuardar_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnGuardar.Checked)
            {
                // Habilitar campos para guardar
                cbmMarcas.Enabled = true;
                txtModelo.Enabled = true;
                btnGuardar.Enabled = true;

                // Deshabilitar campos para eliminar
                cbmModelos.Enabled = false;
                btnEliminar.Enabled = false;
                rbnEliminar.Checked = false;
            }
        }

        private void rbnEliminar_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnEliminar.Checked)
            {
                // Habilitar campos para eliminar
                cbmModelos.Enabled = true;
                btnEliminar.Enabled = true;

                // Deshabilitar campos para guardar
                cbmMarcas.Enabled = false;
                txtModelo.Enabled = false;
                btnGuardar.Enabled = false;
                rbnGuardar.Checked = false;
            }
        }

        private void FAgregarModelos_Load(object sender, EventArgs e)
        {
            rbnGuardar.Checked = true;
        }

        private void cbmModelos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbmMarcas.SelectedValue != null && !string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "INSERT INTO Modelos (MarcaID, Nombre) VALUES (@MarcaID, @Nombre)";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@MarcaID", cbmMarcas.SelectedValue);
                            command.Parameters.AddWithValue("@Nombre", txtModelo.Text.Trim());
                            command.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Modelo guardado correctamente.");
                    txtModelo.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el modelo: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Seleccione una marca e ingrese el nombre del modelo.");
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (cbmModelos.SelectedValue != null)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "DELETE FROM Modelos WHERE ModeloID = @ModeloID";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@ModeloID", cbmModelos.SelectedValue);
                            command.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Modelo eliminado correctamente.");
                    CargarModelos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar el modelo: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un modelo para eliminar.");
            }
        }
    }
}

