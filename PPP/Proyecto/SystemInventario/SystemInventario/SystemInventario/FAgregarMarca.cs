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
using System.Data.Sql;

namespace SystemInventario
{
    public partial class FAgregarMarca : Form
    {
        public FAgregarMarca()
        {
            InitializeComponent();
            CargarMarcas();
        }

        private string connectionString = "Data Source=DESKTOP-FGL7JAG;Initial Catalog=INVENTARIO;Integrated Security=True";

        

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar que el campo no esté vacío
            if (string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                MessageBox.Show("El nombre de la marca no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string nuevaMarca = txtMarca.Text.Trim();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Verificar si la marca ya existe
                    string checkQuery = "SELECT COUNT(*) FROM Marcas WHERE Nombre = @Nombre";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Nombre", nuevaMarca);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("La marca ya existe en la base de datos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Insertar la nueva marca en la tabla de Marcas
                    string insertQuery = "INSERT INTO Marcas (Nombre) VALUES (@Nombre)";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@Nombre", nuevaMarca);
                        insertCmd.ExecuteNonQuery();
                    }

                    conn.Close();
                }

                MessageBox.Show("Marca agregada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Cerrar el formulario después de guardar
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al agregar la marca: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbmMarcas_SelectedIndexChanged(object sender, EventArgs e)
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
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Nombre FROM Marcas";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            cbmMarcas.Items.Clear();
                            while (reader.Read())
                            {
                                cbmMarcas.Items.Add(reader["Nombre"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al cargar las marcas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (cbmMarcas.SelectedItem == null)
            {
                MessageBox.Show("Seleccione una marca para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string marcaSeleccionada = cbmMarcas.SelectedItem.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Eliminar la marca seleccionada
                    string query = "DELETE FROM Marcas WHERE Nombre = @Nombre";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", marcaSeleccionada);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Marca eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No se encontró la marca a eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    conn.Close();
                }

                // Actualizar el ComboBox después de eliminar
                CargarMarcas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al eliminar la marca: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
