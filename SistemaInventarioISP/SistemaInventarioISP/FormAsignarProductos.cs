using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;

namespace SistemaInventarioISP
{
    public partial class FormAsignarProductos : Form
    {
        private Timer timerMensaje;
        public FormAsignarProductos()
        {
            InitializeComponent();

            timerMensaje = new Timer();
            timerMensaje.Interval = 3000;
            timerMensaje.Tick += (s, e) =>
            {
                lblMensaje.Visible = false;
                timerMensaje.Stop();
            };
        }


        void MostrarMensaje(string texto, bool esError = false)
        {
            lblMensaje.Text = texto;

            if (esError)
            {
                lblMensaje.ForeColor = Color.White;
                lblMensaje.BackColor = Color.IndianRed;
            }
            else
            {
                lblMensaje.ForeColor = Color.White;
                lblMensaje.BackColor = Color.SeaGreen;
            }

            lblMensaje.Visible = true;
            panelContenedor.Visible = true;
            panelContenedor.BringToFront();

            timerMensaje.Stop(); // reinicia si ya estaba activo
            timerMensaje.Start();
        }

        void ConfigurarGrid()
        {
            try
            {
                Font myfont = new Font(dgvDatos.Font, FontStyle.Bold);

                dgvDatos.ColumnCount = 5;
                dgvDatos.Rows.Clear();

                dgvDatos.Columns[0].Name = "IDproductos";
                dgvDatos.Columns[1].Name = "Nombre";
                dgvDatos.Columns[2].Name = "Marca";
                dgvDatos.Columns[3].Name = "Modelo";
                dgvDatos.Columns[4].Name = "Cantidad";

                dgvDatos.Columns[0].Visible = false;   // idusuario oculto

                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDatos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                dgvDatos.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatos.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatos.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                //dgvDatos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dgvDatos.ColumnHeadersHeight = 50;
                dgvDatos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.ColumnHeadersDefaultCellStyle.Font = myfont;
                dgvDatos.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al configurar el grid: " + ex.Message, true);
            }
        }

        void MostrarInformacionProducto(string busqueda = "")
        {
            if (string.IsNullOrWhiteSpace(busqueda))
            {
                return;
            }

            try
            {
                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("filtro_productos_det", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_encontrar", busqueda);

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count == 0)
                            {
                                if (!string.IsNullOrWhiteSpace(busqueda))
                                {
                                    MostrarMensaje("Producto no encontrado", true);
                                }
                                LimpiarCamposBusqueda();
                                return;
                            }

                            DataRow row = dt.Rows[0];

                            // Asignar los valores a los controles correspondientes
                            txtID.Text = row["idProductos"].ToString();
                            txtNombreProducto.Text = row["Nombre"].ToString();
                            txtMarca.Text = row["marca"].ToString();
                            txtModelo.Text = row["modelo"].ToString();
                            txtDisponible.Text = row["cantidad"].ToString();
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MostrarMensaje("Error de base de datos: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al procesar la información: " + ex.Message, true);
            }
        }

        private void CargarTecnicos()
        {
            try
            {
                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("mostrar_tecnicos", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {

                            cbxTecnico.Items.Clear(); // Limpiar elementos previos

                            cbxTecnico.Items.Add(new DatosTecnicos()
                            {
                                Id = 0,
                                Nombres = "Seleccione una tecnico"
                            });

                            while (reader.Read())
                            {
                                DatosTecnicos carreras = new DatosTecnicos()
                                {
                                    Id = Convert.ToInt32(reader["idTecnicos"]),
                                    Nombres = reader["NombreTecnico"].ToString(),
                                    Apellidos = reader["ApellidosTecnico"].ToString()
                                };
                                cbxTecnico.Items.Add(carreras);
                            }
                        }
                    }
                }
                cbxTecnico.SelectedIndex = 0;
            }
            catch (MySqlException ex)
            {
                MostrarMensaje("Error al cargar los tecnicos: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en el combobox: " + ex.Message, true);
            }
        }

        private void FormAsignarProductos_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            MostrarInformacionProducto();
            CargarTecnicos();
        }

        private void txtCodigoBarra_TextChanged(object sender, EventArgs e)
        {
            string textoBusqueda = txtCodigoBarra.Text.Trim();

            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                LimpiarCamposBusqueda();
            }
            else
            {
                MostrarInformacionProducto(textoBusqueda);
            }
        }

        private void txtMarcaoNombre_TextChanged(object sender, EventArgs e)
        {
            string textoBusqueda = txtMarcaoNombre.Text.Trim();

            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                LimpiarCamposBusqueda();
            }
            else
            {
                MostrarInformacionProducto(textoBusqueda);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int cantidadAsignar = 0;
            int stockDisponible = 0;

            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MostrarMensaje("Debe seleccionar un producto", true);
                return;
            }

            if (!int.TryParse(txtCantidad.Text.Trim(), out cantidadAsignar) || cantidadAsignar <= 0)
            {
                MostrarMensaje("Por favor, ingrese una cantidad mayor a cero", true);
                return;
            }

            if (!int.TryParse(txtDisponible.Text.Trim(), out stockDisponible))
            {
                MostrarMensaje("No se pudo verificar el stock disponible en bodega", true);
                return;
            }

            if (cantidadAsignar > stockDisponible)
            {
                MostrarMensaje($"No hay suficiente stock. Disponible: {stockDisponible} unidades", true);
                return;
            }

            string idProducto = txtID.Text.Trim();
            DataGridViewRow filaExistente = null;

            foreach (DataGridViewRow row in dgvDatos.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value?.ToString() == idProducto)
                {
                    filaExistente = row;
                    break;
                }
            }

            if (filaExistente != null)
            {
                filaExistente.Cells[4].Value = cantidadAsignar;
                MostrarMensaje("Se actualizó la cantidad del producto en la lista");
            }
            else
            {
                dgvDatos.Rows.Add(
                    idProducto,
                    txtMarca.Text.Trim(),
                    txtNombreProducto.Text.Trim(),
                    txtModelo.Text.Trim(),
                    cantidadAsignar
                );
                MostrarMensaje("Producto agregado a la lista");
            }
            LimpiarCamposBusqueda();
        }

        string ObtenerJsonEquipos()
        {
            List<string> objetos = new List<string>();

            foreach (DataGridViewRow row in dgvDatos.Rows)
            {
                // Evita filas vacías
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value != null && row.Cells[4].Value != null)
                {
                    string id = row.Cells[0].Value.ToString();
                    string cant = row.Cells[4].Value.ToString();

                    objetos.Add($"{{\"id\":{id},\"cant\":{cant}}}");
                }
            }

            string resultado = objetos.Count > 0 ? "[" + string.Join(", ", objetos) + "]" : "[]";

            return resultado;
        }

        private void LimpiarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtCantidad,txtID,txtCodigoBarra, txtModelo,
                txtMarcaoNombre,txtMarca,txtDisponible,txtNombreProducto
            };
            foreach (TextBox txt in campos)
            {
                txt.Clear();
            }
            cbxTecnico.SelectedIndex = 0;
        }

        private void LimpiarCamposBusqueda()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtID,txtCodigoBarra, txtModelo,
                txtMarcaoNombre,txtMarca,txtDisponible,txtNombreProducto
            };
            foreach (TextBox txt in campos)
            {
                txt.Clear();
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (cbxTecnico.SelectedItem == null || cbxTecnico.SelectedIndex == 0 || dgvDatos.Rows.Count == 0)
            {
                MostrarMensaje("Verifique el técnico seleccionado y que la lista no esté vacía", true);
                return;
            }

            try
            {
                DatosTecnicos tecnicoSeleccionado = (DatosTecnicos)cbxTecnico.SelectedItem;
                int idTecnico = tecnicoSeleccionado.Id;
                string cantidad = txtCantidad.Text.Trim();

                string jsonProductos = ObtenerJsonEquipos();

                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("asignar_equipos", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_idTecnicos", idTecnico);
                        cmd.Parameters.AddWithValue("p_cantidad", cantidad);
                        cmd.Parameters.AddWithValue("p_productos_json", jsonProductos);

                        cmd.ExecuteNonQuery();
                    }
                }

                MostrarMensaje("Asignación de equipos realizada con éxito");
                LimpiarCampos();
                dgvDatos.Rows.Clear();
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al procesar la transacción: " + ex.Message, true);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow != null)
                dgvDatos.Rows.Remove(dgvDatos.CurrentRow);
        }

        private void cbxManual_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxManual.Checked)
            {
                txtCodigoBarra.Enabled = false;
                txtCodigoBarra.Clear();
                label3.Enabled = false;

                txtMarcaoNombre.Enabled = true;
                txtMarcaoNombre.Focus(); // Mueve el cursor automáticamente al campo del Nombre
                label1.Enabled = true;
            }
            else
            {
                txtMarcaoNombre.Enabled = false;
                txtMarcaoNombre.Clear();
                label1.Enabled = false;

                txtCodigoBarra.Enabled = true;
                txtCodigoBarra.Focus(); // Devuelve el cursor al campo de codigo de barra
                label3.Enabled = true;
            }
        }

        private void tsButtonHistorial_Click(object sender, EventArgs e)
        {
            FormRegistrosAsignacion frmp = new FormRegistrosAsignacion();
            frmp.ShowDialog(this);
            frmp.Owner = this;
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MostrarMensaje("Solo se aceptan números", true);
            }
        }
    }
    class DatosTecnicos
    {
        public int Id { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }

        public override string ToString()
        {
            return $"{Nombres} {Apellidos}".Trim();
        }
    }
}
