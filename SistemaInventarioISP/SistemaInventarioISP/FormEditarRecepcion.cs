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
    public partial class FormEditarRecepcion : Form
    {
        private Timer timerMensaje;
        public FormEditarRecepcion()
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

        void ConfigurarGrid()
        {
            try
            {
                Font myfont = new Font(dgvDatos.Font, FontStyle.Bold);

                dgvDatos.ColumnCount = 9;
                dgvDatos.Rows.Clear();

                dgvDatos.Columns[0].Name = "idEntradProductos";
                dgvDatos.Columns[1].Name = "Código";
                dgvDatos.Columns[2].Name = "Nombre";
                dgvDatos.Columns[3].Name = "Marca";
                dgvDatos.Columns[4].Name = "Modelo";
                dgvDatos.Columns[5].Name = "Proveedor";
                dgvDatos.Columns[6].Name = "Cantidad";
                dgvDatos.Columns[7].Name = "Observacion";
                dgvDatos.Columns[8].Name = "fecha";

                dgvDatos.Columns[0].Visible = false;   // idusuario oculto

                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDatos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                dgvDatos.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatos.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatos.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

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

        void LlenarGrid(string busqueda = "", DateTime? fechaFiltro = null)
        {
            try
            {
                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("filtro_entrada_productos", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_encontrar", busqueda);

                        if (fechaFiltro.HasValue)
                        {
                            cmd.Parameters.AddWithValue("p_fecha", fechaFiltro.Value.ToString("yyyy-MM-dd"));
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("p_fecha", DBNull.Value);
                        }

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvDatos.Rows.Clear();

                            if (dt.Rows.Count == 0)
                            {
                                if (fechaFiltro.HasValue)
                                {
                                    MostrarMensaje("No hay registros con esa fecha", true);
                                }
                                else
                                {
                                    MostrarMensaje("No se encontró el producto", true);
                                }
                                return;
                            }

                            foreach (DataRow row in dt.Rows)
                            {
                                string fechaFormateada = row[8] == DBNull.Value ? "Sin registros"
                                   : Convert.ToDateTime(row[8]).ToString("dd/MM/yyyy");

                                dgvDatos.Rows.Add(
                                    row[0].ToString(), // idusuarios
                                    row[1].ToString(), // nombreUsuario
                                    row[2].ToString(), // apellidosUsuario
                                    row[3].ToString(), // idusuarios
                                    row[4].ToString(), // nombreUsuario
                                    row[5].ToString(),
                                    row[6].ToString(),
                                    row[7].ToString(),
                                    fechaFormateada
                                );

                            }
                        }
                    }
                }
                //objUtil.ColorearGrid(dgvDatos, colors[0], colors[8]);
            }
            catch (MySqlException ex)
            {
                MostrarMensaje("Error al cargar a los asesores: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en los datos datos de los asesores: " + ex.Message, true);
            }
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

        private void FormEditarRecepcion_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            LlenarGrid();
            CargarProveedores();
            dtpFechaFiltro.Checked = false;
        }

        private void CargarProveedores()
        {
            try
            {
                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("mostrar_proveedores", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {

                            cbxProveedor.Items.Clear(); // Limpiar elementos previos

                            cbxProveedor.Items.Add(new DatosItem()
                            {
                                Id = 0,
                                Nombre = "Seleccione una proveedor"
                            });

                            while (reader.Read())
                            {
                                DatosItem carreras = new DatosItem()
                                {
                                    Id = Convert.ToInt32(reader["idProveedores"]),
                                    Nombre = reader["nombreProveedor"].ToString()
                                };
                                cbxProveedor.Items.Add(carreras);
                            }
                        }
                    }
                }
                cbxProveedor.SelectedIndex = 0;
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

        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvDatos.Rows[e.RowIndex];

                txtID.Text = fila.Cells["idEntradProductos"].Value.ToString();
                txtCantidad.Text = fila.Cells["Cantidad"].Value.ToString();
                txtObservacion.Text = fila.Cells["Observacion"].Value.ToString();

                if (fila.Cells["Proveedor"].Value != null)
                {
                    string nombreEstadoGrid = fila.Cells["Proveedor"].Value.ToString();
                    int indice = cbxProveedor.FindStringExact(nombreEstadoGrid);

                    if (indice != -1)
                    {
                        cbxProveedor.SelectedIndex = indice;
                    }
                }
            }
        }

        private void LimpiarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtCantidad, txtObservacion,txtID
            };
            foreach (TextBox txt in campos)
            {
                txt.Clear();
            }
            cbxProveedor.SelectedIndex = 0;
        }

        private bool ValidarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtCantidad, txtObservacion
            };

            foreach (TextBox txt in campos)
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    string nombreCampo = txt.Tag != null ? txt.Tag.ToString() : "este campo";
                    MostrarMensaje($"El campo {nombreCampo} esta vacío", true);
                    txt.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MostrarMensaje("Seleccione una recepción", true);
                return false;
            }

            if (cbxProveedor.SelectedIndex == 0)
            {
                MostrarMensaje("Debe seleccionar un proveedor", true);
                cbxProveedor.Focus();
                return false;
            }

            int cantidad;

            if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad <= 0)
            {
                MostrarMensaje("Ingrese una cantidad válida mayor a cero", true);
                txtCantidad.Focus();
                return false;
            }

            return true;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;
            // 3. Ejecutar la inserción
            try
            {
                DatosItem proveedorSeleccionado = (DatosItem)cbxProveedor.SelectedItem;
                int idProveedor = proveedorSeleccionado.Id;
                int IDproducto = Convert.ToInt32(txtID.Text);
                string Cantidad = txtCantidad.Text.Trim();
                string comentario = txtObservacion.Text.Trim();

                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("actualizar_entrada_productos", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_idEntradProductos", IDproducto);
                        cmd.Parameters.AddWithValue("p_Cantidad", Cantidad);
                        cmd.Parameters.AddWithValue("p_idProveedores", idProveedor);
                        cmd.Parameters.AddWithValue("p_observacion", comentario);

                        cmd.ExecuteNonQuery();
                    }
                }
                MostrarMensaje("Recepción actualizada correctamente");
                LimpiarCampos();
                LlenarGrid();
            }
            catch (MySqlException ex)
            {
                MostrarMensaje("Error al guardar los cambios: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en los campos: " + ex.Message, true);
            }
        }

        private void AplicarFiltros()
        {
            DateTime? fechaSeleccionada = dtpFechaFiltro.Checked ? dtpFechaFiltro.Value : (DateTime?)null;

            LlenarGrid(txtFiltro.Text, fechaSeleccionada);
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void dtpFechaFiltro_ValueChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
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
}