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
    public partial class FProductos : Form
    {



        // Cadena de conexión
        private string connectionString = "Data Source=DESKTOP-FGL7JAG;Initial Catalog=INVENTARIO;Integrated Security=True";

        public FProductos()
        {
            InitializeComponent();
            CargarMarcas();
            CargarDatos();
            CargarProveedores();
        }

        // Método para cargar las marcas en el ComboBox
        private void CargarMarcas()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MarcaID, Nombre FROM Marcas";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cbmMarca.DisplayMember = "Nombre";
                cbmMarca.ValueMember = "MarcaID";
                cbmMarca.DataSource = dt;
            }

            // Asignar evento al cambio de selección en el ComboBox de marcas
            cbmMarca.SelectedIndexChanged += cbmMarca_SelectedIndexChanged_1;
        }

        // Evento para cargar datos de marcas
        private void cbmMarca_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbmMarca.SelectedValue is int marcaID)
            {
                CargarModelos(marcaID);
            }
        }

        // Método para cargar los modelos correspondientes a una marca
        private void CargarModelos(int marcaID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ModeloID, Nombre FROM Modelos WHERE MarcaID = @MarcaID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@MarcaID", marcaID);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cbmModelo.DisplayMember = "Nombre";
                cbmModelo.ValueMember = "ModeloID";
                cbmModelo.DataSource = dt;
            }
        }

        // Método para guardar un nuevo registro
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar selección
                if (cbmMarca.SelectedValue == null || cbmModelo.SelectedValue == null || cbmProveedores.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar una marca, un modelo y un proveedor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Obtener valores de entrada
                int marcaID = (int)cbmMarca.SelectedValue;
                int modeloID = (int)cbmModelo.SelectedValue;
                int año = int.Parse(txtAño.Text);
                int existencia = int.Parse(txtEstado.Text);
                string transmision = txtTransmision.Text.Trim();
                decimal precio = decimal.Parse(txtPrecio.Text);
                string color = txtColor.Text.Trim();
                string detalles = txtDetalles.Text.Trim();
                int proveedorID = (int)cbmProveedores.SelectedValue;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Vehiculos 
                             (MarcaID, ModeloID, Año, Existencias, Transmision, Precio, Color, Caracteristicas_Adicionales, ProveedorID)
                             VALUES 
                             (@MarcaID, @ModeloID, @Año, @Existencias, @Transmision, @Precio, @Color, @Detalles, @ProveedorID)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Agregar parámetros
                        cmd.Parameters.AddWithValue("@MarcaID", marcaID);
                        cmd.Parameters.AddWithValue("@ModeloID", modeloID);
                        cmd.Parameters.AddWithValue("@Año", año);
                        cmd.Parameters.AddWithValue("@Existencias", existencia);
                        cmd.Parameters.AddWithValue("@Transmision", transmision);
                        cmd.Parameters.AddWithValue("@Precio", precio);
                        cmd.Parameters.AddWithValue("@Color", color);
                        cmd.Parameters.AddWithValue("@Detalles", detalles);
                        cmd.Parameters.AddWithValue("@ProveedorID", proveedorID);

                        // Ejecutar consulta
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        MessageBox.Show("Vehículo guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Recargar datos
                        CargarDatos();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error en la base de datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Cargar ID de vehiculo
        private int ObtenerIDVehiculo()
        {
            return int.Parse(dtgMostrar.CurrentRow.Cells["VehiculoID"].Value.ToString());
        }
        //Cargar ID de Marca 
        private int ObtenerIDMarca(string nombreMarca)
        {
            return ObtenerID("SELECT MarcaID FROM Marcas WHERE Nombre = @Nombre", nombreMarca);
        }
        //cargar ID de Modelo
        private int ObtenerIDModelo(string nombreModelo)
        {
            return ObtenerID("SELECT ModeloID FROM Modelos WHERE Nombre = @Nombre", nombreModelo);
        }

        // Método para cargar datos en el DataGridView (ya existente)
        private void CargarDatos()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT 
                                    v.VehiculoID, 
                                    ma.Nombre AS Marca,
                                    mo.Nombre AS Modelo,
                                    v.Año,
                                    v.Existencias,
                                    v.Transmision,
                                    v.Precio,
                                    v.Color,
                                    v.Caracteristicas_Adicionales AS Detalles,
                                    p.Nombre AS Proveedor
                                 FROM 
                                    Vehiculos v
                                 INNER JOIN 
                                    Marcas ma ON v.MarcaID = ma.MarcaID
                                 INNER JOIN 
                                    Modelos mo ON v.ModeloID = mo.ModeloID
                                 INNER JOIN 
                                    Proveedores p ON v.ProveedorID = p.ProveedorID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dtgMostrar.DataSource = dt;

                // Ocultar la columna VehiculoID
                if (dtgMostrar.Columns["VehiculoID"] != null)
                {
                    dtgMostrar.Columns["VehiculoID"].Visible = false;
                }
            }
        }

        // Método para obtener el ID de un proveedor
        private int ObtenerIDProveedor(string nombreProveedor)
        {
            return ObtenerID("SELECT ProveedorID FROM Proveedores WHERE Nombre = @Nombre", nombreProveedor);
        }

        private int ObtenerID(string query, string parametro)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", parametro);
                        conn.Open();
                        var result = cmd.ExecuteScalar();

                        if (result == null)
                        {
                            // No se encontró el registro en la base de datos
                            return 0;
                        }

                        return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener el ID: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        

        private void dtgMostrar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
    {
                DataGridViewRow row = dtgMostrar.Rows[e.RowIndex];

                cbmMarca.Text = row.Cells["Marca"].Value.ToString();
                cbmModelo.Text = row.Cells["Modelo"].Value.ToString();
                txtAño.Text = row.Cells["Año"].Value.ToString();
                txtEstado.Text = row.Cells["Existencias"].Value.ToString();
                txtTransmision.Text = row.Cells["Transmision"].Value.ToString();
                txtPrecio.Text = row.Cells["Precio"].Value.ToString();
                txtColor.Text = row.Cells["Color"].Value.ToString();
                txtDetalles.Text = row.Cells["Detalles"].Value.ToString();
                cbmProveedores.Text = row.Cells["Proveedor"].Value.ToString(); 
            }
        }

        //Eliminar datos con el boton
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Vehiculos WHERE VehiculoID = @VehiculoID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@VehiculoID", ObtenerIDVehiculo());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Vehículo eliminado correctamente.");
                    CargarDatos();
                }
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Vehiculos
                                 SET MarcaID = @MarcaID,
                                     ModeloID = @ModeloID,
                                     Año = @Año,
                                     Existencias = @Existencias,
                                     Transmision = @Transmision,
                                     Precio = @Precio,
                                     Color = @Color,
                                     Caracteristicas_Adicionales = @Detalles,
                                     ProveedorID = @ProveedorID
                                 WHERE VehiculoID = @VehiculoID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@VehiculoID", ObtenerIDVehiculo());
                    cmd.Parameters.AddWithValue("@MarcaID", ObtenerIDMarca(cbmMarca.Text));
                    cmd.Parameters.AddWithValue("@ModeloID", ObtenerIDModelo(cbmModelo.Text));
                    cmd.Parameters.AddWithValue("@Año", int.Parse(txtAño.Text));
                    cmd.Parameters.AddWithValue("@Existencias", txtEstado.Text);
                    cmd.Parameters.AddWithValue("@Transmision", txtTransmision.Text);
                    cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text));
                    cmd.Parameters.AddWithValue("@Color", txtColor.Text);
                    cmd.Parameters.AddWithValue("@Detalles", txtDetalles.Text);
                    cmd.Parameters.AddWithValue("@ProveedorID", (int)cbmProveedores.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Vehículo editado correctamente.");
                    CargarDatos();
                }
            }
        }
        private void CargarProveedores()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ProveedorID, Nombre FROM Proveedores";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cbmProveedores.DisplayMember = "Nombre";
                cbmProveedores.ValueMember = "ProveedorID";
                cbmProveedores.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
                FAgregarMarca Marca = new FAgregarMarca();
                Marca.Show();
            
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarDatos();
            CargarMarcas();
            CargarProveedores();
            
        }

        private void btnAgregarModelo_Click(object sender, EventArgs e)
        {
            FAgregarModelos Model = new FAgregarModelos();
            Model.Show();
        }

        private void btnAgregarProveedor_Click(object sender, EventArgs e)
        {
            FProveedores proveee = new FProveedores();  
            proveee.Show();
        }
    }
}



