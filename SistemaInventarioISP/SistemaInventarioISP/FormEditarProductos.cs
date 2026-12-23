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
    public partial class FormEditarProductos : Form
    {
        private Timer timerMensaje;
        public FormEditarProductos()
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

                dgvDatos.ColumnCount = 8;
                dgvDatos.Rows.Clear();

                dgvDatos.Columns[0].Name = "IDproductos";
                dgvDatos.Columns[1].Name = "Código";
                dgvDatos.Columns[2].Name = "Nombre";
                dgvDatos.Columns[3].Name = "Marca";
                dgvDatos.Columns[4].Name = "Modelo";
                dgvDatos.Columns[5].Name = "Categoría";
                dgvDatos.Columns[6].Name = "Tipo Unidad";
                dgvDatos.Columns[7].Name = "Estado";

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

        void LlenarGrid(string busqueda = "")
        {
            try
            {
                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("filtrar_productos", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_encontrar", busqueda);

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvDatos.Rows.Clear();

                            if (dt.Rows.Count == 0)
                            {
                                MostrarMensaje("Producto no encontrado", true);
                                return;
                            }
                            foreach (DataRow row in dt.Rows)
                            {
                                dgvDatos.Rows.Add(
                                    row[0].ToString(), // idusuarios
                                    row[1].ToString(), // nombreUsuario
                                    row[2].ToString(), // apellidosUsuario
                                    row[3].ToString(), // idusuarios
                                    row[4].ToString(), // nombreUsuario
                                    row[5].ToString(),
                                    row[6].ToString(),
                                    row[7].ToString()
                                );

                            }
                        }
                    }
                }
                //objUtil.ColorearGrid(dgvDatos, colors[0], colors[8]);
            }
            catch (MySqlException ex)
            {
                MostrarMensaje("Error al cargar a los equipos: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en los datos datos de los equipos: " + ex.Message, true);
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


        private void CargarEstadoProducto()
        {
            cbxEstadoProducto.Items.Clear();

            cbxEstadoProducto.Items.Add(new DatosItem { Id = -1, Nombre = "Seleccione una opción" });
            cbxEstadoProducto.Items.Add(new DatosItem { Id = 1, Nombre = "Alta" });
            cbxEstadoProducto.Items.Add(new DatosItem { Id = 0, Nombre = "Baja" });
            cbxEstadoProducto.SelectedIndex = 0;
        }

        private void LimpiarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtCodigoBarra, txtID,txtMarca,txtModelo, txtNombreProducto
            };
            foreach (TextBox txt in campos)
            {
                txt.Clear();
            }
            cbxCategoria.SelectedIndex = 0;
            cbxTipoUnidad.SelectedIndex = 0;
            cbxEstadoProducto.SelectedIndex = 0;
        }

        private bool ValidarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtCodigoBarra, txtNombreProducto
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

            if (cbxCategoria.SelectedIndex == 0)
            {
                MostrarMensaje("Debe seleccionar la categoría del producto", true);
                cbxCategoria.Focus();
                return false;
            }

            if (cbxEstadoProducto.SelectedIndex == 0)
            {
                MostrarMensaje("Debe seleccionar el estado el producto", true);
                cbxEstadoProducto.Focus();
                return false;
            }

            if (cbxTipoUnidad.SelectedIndex == 0)
            {
                MostrarMensaje("Seleccione el tipo de unidad", true);
                cbxTipoUnidad.Focus();
                return false;
            }

            return true;
        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;
            // 3. Ejecutar la inserción
            try
            {
                DatosItem tipoUnidadSeleccionado = (DatosItem)cbxTipoUnidad.SelectedItem;
                int idTipoUnidad = tipoUnidadSeleccionado.Id;
                DatosItem categoriaSeleccionada = (DatosItem)cbxCategoria.SelectedItem;
                int idCategoria = categoriaSeleccionada.Id;
                int valorActivo = ((DatosItem)cbxEstadoProducto.SelectedItem).Id;
                int IDproducto = Convert.ToInt32(txtID.Text);
                string codigoBarra = txtCodigoBarra.Text.Trim();
                string marca = txtMarca.Text.Trim();
                string nombreProducto = txtNombreProducto.Text.Trim();
                string modelo = txtModelo.Text.Trim();

                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("actualizar_productos", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_idProducto", IDproducto);
                        cmd.Parameters.AddWithValue("p_codigoBarra", codigoBarra);
                        cmd.Parameters.AddWithValue("p_marca", marca);
                        cmd.Parameters.AddWithValue("p_nombreProducto", nombreProducto);
                        cmd.Parameters.AddWithValue("p_modelo", modelo);
                        cmd.Parameters.AddWithValue("p_idCategoria", idCategoria);
                        cmd.Parameters.AddWithValue("p_idTipoUnidad", idTipoUnidad);
                        cmd.Parameters.AddWithValue("p_ActivoProducto", valorActivo);

                        cmd.ExecuteNonQuery();
                    }
                }
                MostrarMensaje("Equipo actualizado correctamente");
                //LimpiarCampos();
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

        private void FormEditarProductos_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            LlenarGrid();
            CargarCategorias();
            CargarTipoUnidad();
            CargarEstadoProducto();
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            LlenarGrid(txtFiltro.Text.Trim());
        }


        private void CargarCategorias()
        {
            try
            {
                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("mostrar_categoria", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {

                            cbxCategoria.Items.Clear(); // Limpiar elementos previos

                            cbxCategoria.Items.Add(new DatosItem()
                            {
                                Id = 0,
                                Nombre = "Seleccione una categoria"
                            });

                            while (reader.Read())
                            {
                                DatosItem carreras = new DatosItem()
                                {
                                    Id = Convert.ToInt32(reader["idCategoria"]),
                                    Nombre = reader["nombreCategoria"].ToString()
                                };
                                cbxCategoria.Items.Add(carreras);
                            }
                        }
                    }
                }
                cbxCategoria.SelectedIndex = 0;
            }
            catch (MySqlException ex)
            {
                MostrarMensaje("Error al cargar las categorías: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en el combobox: " + ex.Message, true);
            }
        }


        private void CargarTipoUnidad()
        {
            try
            {
                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("mostrar_tipo_unidad", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {

                            cbxTipoUnidad.Items.Clear(); // Limpiar elementos previos

                            cbxTipoUnidad.Items.Add(new DatosItem()
                            {
                                Id = 0,
                                Nombre = "Seleccione el tipo de unidad"
                            });

                            while (reader.Read())
                            {
                                DatosItem carreras = new DatosItem()
                                {
                                    Id = Convert.ToInt32(reader["idTipoUnidad"]),
                                    Nombre = reader["tipoUnidad"].ToString()
                                };
                                cbxTipoUnidad.Items.Add(carreras);
                            }
                        }
                    }
                }
                cbxTipoUnidad.SelectedIndex = 0;
            }
            catch (MySqlException ex)
            {
                MostrarMensaje("Error al cargar el tipo de unidad: " + ex.Message, true);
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

                txtID.Text = fila.Cells["IDproductos"].Value.ToString();
                txtCodigoBarra.Text = fila.Cells["Código"].Value.ToString();
                txtNombreProducto.Text = fila.Cells["Nombre"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtModelo.Text = fila.Cells["Modelo"].Value.ToString();

                if (fila.Cells["Estado"].Value != null)
                {
                    string nombreEstadoGrid = fila.Cells["Estado"].Value.ToString();
                    int indice = cbxEstadoProducto.FindStringExact(nombreEstadoGrid);

                    if (indice != -1)
                    {
                        cbxEstadoProducto.SelectedIndex = indice;
                    }
                }

                if (fila.Cells["Categoría"].Value != null)
                {
                    string nombreActivoGrid = fila.Cells["Categoría"].Value.ToString();
                    int indice = cbxCategoria.FindStringExact(nombreActivoGrid);

                    if (indice != -1)
                    {
                        cbxCategoria.SelectedIndex = indice;
                    }
                }
                if (fila.Cells["Tipo Unidad"].Value != null)
                {
                    string nombreActivoGrid = fila.Cells["Tipo Unidad"].Value.ToString();
                    int indice = cbxTipoUnidad.FindStringExact(nombreActivoGrid);

                    if (indice != -1)
                    {
                        cbxTipoUnidad.SelectedIndex = indice;
                    }
                }
            }
        }
    }
}
