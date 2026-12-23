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
    public partial class FormEditarTrabajadores : Form
    {
        private Timer timerMensaje;
        public FormEditarTrabajadores()
        {
            InitializeComponent();

            timerMensaje = new Timer();
            timerMensaje.Interval = 3000;
            timerMensaje.Tick += (s, e) =>
            {
                lblMensaje.Visible = false;
                timerMensaje.Stop();
            };

            txtTelefono.Mask = "0000000000"; // Obliga a 10 dígitos numéricos
            txtTelefono.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals; // Solo nos da los números al leer .Text

            txtTelefono.ShortcutsEnabled = false; // Desactiva Ctrl+C, Ctrl+V, etc.
            txtTelefono.ContextMenuStrip = new ContextMenuStrip(); // Quita el menú del clic derecho

        }


        void ConfigurarGrid()
        {
            try
            {
                Font myfont = new Font(dgvDatos.Font, FontStyle.Bold);

                dgvDatos.ColumnCount = 7;
                dgvDatos.Rows.Clear();

                dgvDatos.Columns[0].Name = "IDtrabajador";
                dgvDatos.Columns[1].Name = "Número Control";
                dgvDatos.Columns[2].Name = "Nombres";
                dgvDatos.Columns[3].Name = "Apellidos";
                dgvDatos.Columns[4].Name = "Correo";
                dgvDatos.Columns[5].Name = "Teléfono";
                dgvDatos.Columns[6].Name = "Estado";

                dgvDatos.Columns[0].Visible = false;   // idusuario oculto

                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDatos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                dgvDatos.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatos.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatos.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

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
                    using (MySqlCommand cmd = new MySqlCommand("filtro_tecnicos", conexion))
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
                                MostrarMensaje("No se encontro el técnico", true);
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
                                    row[6].ToString()
                                );

                            }
                        }
                    }
                }
                //objUtil.ColorearGrid(dgvDatos, colors[0], colors[8]);
            }
            catch (MySqlException ex)
            {
                MostrarMensaje("Error al cargar a los técnicos: " + ex.Message, true);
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

        private void LimpiarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtID,txtNumeroControl,txtNombres, txtApellidos,
                txtCorreo
            };
            foreach (TextBox txt in campos)
            {
                txt.Clear();
            }
            txtTelefono.Clear();
            cbxEstadoTrabajador.SelectedIndex = -1;
        }

        private bool ValidarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtNumeroControl,txtNombres, txtApellidos, txtCorreo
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
                MostrarMensaje("Seleccione un técnico", true);
                return false;
            }

            string telActual = txtTelefono.Text;

            if (string.IsNullOrEmpty(telActual))
            {
                MostrarMensaje("El campo teléfono esta vacío", true);
                txtTelefono.Focus();
                return false;
            }

            if (txtTelefono.Text.Length != 10)
            {
                MostrarMensaje("El teléfono debe tener 10 dígitos", true);
                txtTelefono.Focus();
                return false;
            }

            string tel = txtTelefono.Text.Trim();
            if (new string(tel[0], 10) == tel) // Detecta si es 1111111111, 2222222222, etc.
            {
                MostrarMensaje("Por favor, ingrese un número de teléfono real", true);
                txtTelefono.Focus();
                return false;
            }

            if (cbxEstadoTrabajador.SelectedIndex == 0)
            {
                MostrarMensaje("Seleccione el estado del técnico", true);
                cbxEstadoTrabajador.Focus();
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
                int valorActivo = ((DatosItem)cbxEstadoTrabajador.SelectedItem).Id;
                int IDusuario = Convert.ToInt32(txtID.Text);
                string nombreUsuario = txtNombres.Text.Trim();
                string apellidoUsuario = txtApellidos.Text.Trim();
                string numeroControl = txtNumeroControl.Text.Trim();
                string telefonoUsuario = txtTelefono.Text.Trim();
                string correoUsuario = txtCorreo.Text.Trim();

                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("actualizar_tecnicos", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_idTecnico", IDusuario);
                        cmd.Parameters.AddWithValue("p_numTecnico", numeroControl);
                        cmd.Parameters.AddWithValue("p_nombreTecnico", nombreUsuario);
                        cmd.Parameters.AddWithValue("p_apellidoTecnico", apellidoUsuario);
                        cmd.Parameters.AddWithValue("p_correoTecnico", correoUsuario);
                        cmd.Parameters.AddWithValue("p_telefonoTecnico", telefonoUsuario);
                        cmd.Parameters.AddWithValue("p_activoTecnico", valorActivo);

                        cmd.ExecuteNonQuery();
                    }
                }
                MostrarMensaje("Técnico actualizado correctamente");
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


        private void CargarEstadTrabajador()
        {
            cbxEstadoTrabajador.Items.Clear();

            cbxEstadoTrabajador.Items.Add(new DatosItem { Id = -1, Nombre = "Seleccione una opción" });
            cbxEstadoTrabajador.Items.Add(new DatosItem { Id = 1, Nombre = "Activo" });
            cbxEstadoTrabajador.Items.Add(new DatosItem { Id = 0, Nombre = "Inactivo" });
            cbxEstadoTrabajador.SelectedIndex = 0;
        }

        private void FormEditarTrabajadores_Load(object sender, EventArgs e)
        {
            txtFiltro.Focus();
            ConfigurarGrid();
            LlenarGrid();
            CargarEstadTrabajador();
           
        }

        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvDatos.Rows[e.RowIndex];
                bool hayCamposVacios = false;
                foreach (DataGridViewCell celda in fila.Cells)
                {
                    if (celda.Value == null || string.IsNullOrWhiteSpace(celda.Value.ToString()))
                    {
                        hayCamposVacios = true;
                        break;
                    }
                }

                if (hayCamposVacios)
                {
                    MostrarMensaje("Hay campos vacios en la fila seleccionada", true);
                    return;
                }
                txtID.Text = fila.Cells["IDtrabajador"].Value.ToString();
                txtNombres.Text = fila.Cells["Nombres"].Value.ToString();
                txtApellidos.Text = fila.Cells["Apellidos"].Value.ToString();
                txtNumeroControl.Text = fila.Cells["Número Control"].Value.ToString();
                txtTelefono.Text = fila.Cells["Teléfono"].Value.ToString();
                txtCorreo.Text = fila.Cells["Correo"].Value.ToString();
                if (fila.Cells["Estado"].Value != null)
                {
                    string nombreEstadoGrid = fila.Cells["Estado"].Value.ToString();
                    int indice = cbxEstadoTrabajador.FindStringExact(nombreEstadoGrid);

                    if (indice != -1)
                    {
                        cbxEstadoTrabajador.SelectedIndex = indice;
                    }
                }
            }
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            LlenarGrid(txtFiltro.Text.Trim());
        }

        private void txtTelefono_MouseClick(object sender, MouseEventArgs e)
        {
            int posicionLimpia = txtTelefono.Text.Length;

            if (txtTelefono.SelectionStart > posicionLimpia)
            {
                txtTelefono.SelectionStart = posicionLimpia;
            }
        }

        private void txtTelefono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift && e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Space)
            {
                e.SuppressKeyPress = true;
                MostrarMensaje("Solo se aceptan números", true);
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '_' || e.KeyChar == (char)Keys.Space)
            {
                e.Handled = true; // Detiene la tecla antes de que el control la procese
                return;
            }

            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MostrarMensaje("Solo se aceptan números", true);
            }
        }
    }
}
