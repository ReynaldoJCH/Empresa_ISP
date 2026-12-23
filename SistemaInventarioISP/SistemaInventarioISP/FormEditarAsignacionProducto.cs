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
    public partial class FormEditarAsignacionProducto : Form
    {
        private int _idAsignacion;

        private Timer timerMensaje;

        private bool huboCambios = false;
        public FormEditarAsignacionProducto(int idAsignacion)
        {
            InitializeComponent();
            _idAsignacion = idAsignacion;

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

            timerMensaje.Stop();
            timerMensaje.Start();
        }

        void ConfigurarGrid()
        {
            try
            {
                Font myfont = new Font(dgvDatos.Font, FontStyle.Bold);

                dgvDatos.ColumnCount = 6;
                dgvDatos.Rows.Clear();

                dgvDatos.Columns[0].Name = "IDproductos";
                dgvDatos.Columns[1].Name = "Código";
                dgvDatos.Columns[2].Name = "Nombre";
                dgvDatos.Columns[3].Name = "Marca";
                dgvDatos.Columns[4].Name = "Modelo";
                dgvDatos.Columns[5].Name = "Cantidad";

                dgvDatos.Columns[0].Visible = false; 
                dgvDatos.Columns[1].Visible = false; 

                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDatos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                dgvDatos.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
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


        private void CargarDatosAsignacion(int idAsignacion)
        {
            try
            {
                if (idAsignacion <= 0)
                {
                    MostrarMensaje("Asignación inválido", true);
                    return;
                }

                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("mostrar_productos_asignados", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("p_idAsignacion", MySqlDbType.Int32).Value = idAsignacion;

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            dgvDatos.Rows.Clear();

                            while (dr.Read())
                            {
                                string idTecnicoBD = dr["idTecnico"]?.ToString() ?? "";

                                for (int i = 0; i < cbxTecnico.Items.Count; i++)
                                {
                                    var item = cbxTecnico.Items[i] as DatosTecnicos;

                                    if (item != null && item.Id.ToString() == idTecnicoBD.Trim())
                                    {
                                        cbxTecnico.SelectedIndex = i;
                                        break;
                                    }
                                }

                                dgvDatos.Rows.Add(
                                    dr["IDproductos"],
                                    dr["Código"],
                                    dr["Nombre"],
                                    dr["Marca"],
                                    dr["Modelo"],
                                    dr["Cantidad"]
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al cargar los datos: " + ex.Message, true);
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
                MostrarMensaje("Error al cargar las carreras: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en el combobox: " + ex.Message, true);
            }
        }


        private void FormEditarAsignacionProducto_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarTecnicos();
            MostrarInformacionProducto();
            CargarDatosAsignacion(_idAsignacion);
        }

        string ObtenerJsonEquipos()
        {
            List<string> objetos = new List<string>();

            foreach (DataGridViewRow row in dgvDatos.Rows)
            {
                // Evita filas vacías
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value != null && row.Cells[5].Value != null)
                {
                    string id = row.Cells[0].Value.ToString();
                    string cant = row.Cells[5].Value.ToString();

                    // se construye la estructura {"id":X, "cant":Y}
                    objetos.Add($"{{\"id\":{id},\"cant\":{cant}}}");
                }
            }

            string resultado = objetos.Count > 0 ? "[" + string.Join(", ", objetos) + "]" : "[]";

            return resultado;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (cbxTecnico.SelectedItem == null || cbxTecnico.SelectedIndex == 0 || dgvDatos.Rows.Count == 0)
            {
                MostrarMensaje("Verifique el técnico seleccionado y que la lista no esté vacía.", true);
                return;
            }

            if (!huboCambios)
            {
                MostrarMensaje("No se han realizado cambios en la asignación", true);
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
                    using (MySqlCommand cmd = new MySqlCommand("actualizar_asignacion_equipos", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_idAsignacion", _idAsignacion);
                        cmd.Parameters.AddWithValue("p_idTecnicos", idTecnico);
                        cmd.Parameters.AddWithValue("p_cantidad", cantidad);
                        cmd.Parameters.AddWithValue("p_productos_json", jsonProductos);

                        cmd.ExecuteNonQuery();
                    }
                }

                MostrarMensaje("Asignación de equipos guardada y stock descontado con éxito.");
                dgvDatos.Rows.Clear();
                LimpiarCampos();

                huboCambios = false;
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
            huboCambios = true;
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

            foreach (DataGridViewRow row in dgvDatos.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == idProducto)
                {
                    MostrarMensaje("Este producto ya fue agregado a la lista", true);
                    return;
                }
            }

            dgvDatos.Rows.Add(
                    idProducto,
                    txtCodigoBarra.Text.Trim(),
                    txtNombreProducto.Text.Trim(),
                    txtMarca.Text.Trim(),
                    txtModelo.Text.Trim(),
                    cantidadAsignar
                );
            MostrarMensaje("Producto agregado a la lista");
            LimpiarCamposBusqueda();

            huboCambios = true;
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

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MostrarMensaje("Solo se aceptan números", true);
            }
        }

        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvDatos.Rows[e.RowIndex];

                txtID.Text = fila.Cells[0].Value.ToString();
                txtCodigoBarra.Text = fila.Cells[1].Value.ToString();
                txtCantidad.Text = fila.Cells[5].Value.ToString();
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
    }
}
