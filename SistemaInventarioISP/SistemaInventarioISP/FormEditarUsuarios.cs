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
using System.Text.RegularExpressions;

namespace SistemaInventarioISP
{
    public partial class FormEditarUsuarios : Form
    {
        private Timer timerMensaje;
        public FormEditarUsuarios()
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

                dgvDatos.ColumnCount = 9;
                dgvDatos.Rows.Clear();

                dgvDatos.Columns[0].Name = "IDusuario";
                dgvDatos.Columns[1].Name = "Número Control";
                dgvDatos.Columns[2].Name = "Nombres";
                dgvDatos.Columns[3].Name = "Apellidos";
                dgvDatos.Columns[4].Name = "Contraseña";
                dgvDatos.Columns[5].Name = "Correo";
                dgvDatos.Columns[6].Name = "Teléfono";
                dgvDatos.Columns[7].Name = "Rol";
                dgvDatos.Columns[8].Name = "Estado";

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

        void LlenarGrid(string busqueda = "")
        {
            try
            {
                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("filtro_usuarios", conexion))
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
                                MostrarMensaje("No se encontro el usuario", true);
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
                                    row[6].ToString(),// apellidosUsuario
                                    row[7].ToString(),
                                    row[8].ToString()// apellidosUsuario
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

        private bool ValidarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtNumeroControlU, txtNombreU, txtApellidosU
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

            string email = txtCorreoU.Text.Trim();
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            if (!Regex.IsMatch(email, pattern))
            {
                txtCorreoU.Focus();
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

            if (cbxRol.SelectedIndex == 0)
            {
                MostrarMensaje("Debe seleccionar un rol", true);
                cbxRol.Focus();
                return false;
            }

            DatosItem estadoSeleccionado = cbxEstadoUsuario.SelectedItem as DatosItem;

            if (estadoSeleccionado == null || estadoSeleccionado.Id == -1)
            {
                MostrarMensaje("Debe seleccionar el estado del usuario", true);
                cbxEstadoUsuario.Focus();
                return false;
            }

            return true;
        }

        private void CargarEstadoUsuario()
        {
            cbxEstadoUsuario.Items.Clear();

            cbxEstadoUsuario.Items.Add(new DatosItem { Id = -1, Nombre = "Seleccione una opción" });
            cbxEstadoUsuario.Items.Add(new DatosItem { Id = 1, Nombre = "Activo" });
            cbxEstadoUsuario.Items.Add(new DatosItem { Id = 0, Nombre = "Inactivo" });
            cbxEstadoUsuario.SelectedIndex = 0;
        }

        private void LimpiarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtNumeroControlU,txtNombreU, txtApellidosU,
                txtCorreoU, txtContrasenaU
            };
            foreach (TextBox txt in campos)
            {
                txt.Clear();
            }
            txtTelefono.Clear();
            cbxRol.SelectedIndex = 0;
            cbxEstadoUsuario.SelectedIndex = -1;
        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;
            // 3. Ejecutar la inserción
            try
            {
                RolesItem rolSeleccionado = (RolesItem)cbxRol.SelectedItem;
                int idRol = rolSeleccionado.Id;
                int valorActivo = ((DatosItem)cbxEstadoUsuario.SelectedItem).Id;
                int IDusuario = Convert.ToInt32(txtID.Text);
                string nombreUsuario = txtNombreU.Text.Trim();
                string apellidoUsuario = txtApellidosU.Text.Trim();
                string numeroControl = txtNumeroControlU.Text.Trim();
                string telefonoUsuario = txtTelefono.Text.Trim();
                string correoUsuario = txtCorreoU.Text.Trim();
                string contrasenaUsuario = txtContrasenaU.Text.Trim();

                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("actualizar_usuarios", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_idUsuarios", IDusuario);
                        cmd.Parameters.AddWithValue("p_numControlUsuario", numeroControl);
                        cmd.Parameters.AddWithValue("p_nombreUsuario", nombreUsuario);
                        cmd.Parameters.AddWithValue("p_apellidoUsuario", apellidoUsuario);
                        cmd.Parameters.AddWithValue("p_contrasenaUsuario", contrasenaUsuario);
                        cmd.Parameters.AddWithValue("p_correoUsuario", correoUsuario);
                        cmd.Parameters.AddWithValue("p_telefonoUsuario", telefonoUsuario);
                        cmd.Parameters.AddWithValue("p_IdrRolUsuario", idRol);
                        cmd.Parameters.AddWithValue("p_activoUsuario", valorActivo);

                        cmd.ExecuteNonQuery();

                      
                    }
                }
                MostrarMensaje("Usuario actualizado correctamente");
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
                txtID.Text = fila.Cells["IDusuario"].Value.ToString();
                txtNombreU.Text = fila.Cells["Nombres"].Value.ToString();
                txtApellidosU.Text = fila.Cells["Apellidos"].Value.ToString();
                txtNumeroControlU.Text = fila.Cells["Número Control"].Value.ToString();
                txtTelefono.Text = fila.Cells["Teléfono"].Value.ToString();
                txtCorreoU.Text = fila.Cells["Correo"].Value.ToString();
                txtContrasenaU.Text = fila.Cells["Contraseña"].Value.ToString();
                if (fila.Cells["Estado"].Value != null)
                {
                    string nombreEstadoGrid = fila.Cells["Estado"].Value.ToString();
                    int indice = cbxEstadoUsuario.FindStringExact(nombreEstadoGrid);

                    if (indice != -1)
                    {
                        cbxEstadoUsuario.SelectedIndex = indice;
                    }
                }

                if (fila.Cells["Rol"].Value != null)
                {
                    string nombreActivoGrid = fila.Cells["Rol"].Value.ToString();
                    int indice = cbxRol.FindStringExact(nombreActivoGrid);

                    if (indice != -1)
                    {
                        cbxRol.SelectedIndex = indice;
                    }
                }
            }
        }


        private void CargarRoles()
        {
            try
            {
                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("mostrarRoles", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            cbxRol.Items.Clear(); // Limpiar elementos previos

                            // Opción inicial predeterminada
                            cbxRol.Items.Add(new RolesItem()
                            {
                                Id = 0,
                                Nombre = "Seleccione un rol"
                            });

                            while (reader.Read())
                            {
                                // 1. Obtenemos el número entero desde la BD (1 o 2)
                                int idRolDesdeBD = Convert.ToInt32(reader["idRoles"]);

                                // 2. Convertimos el número a texto usando sintaxis clásica (C# 6 / VS 2015)
                                string textoMostrar = "";

                                switch (idRolDesdeBD)
                                {
                                    case 1:
                                        textoMostrar = "Administrador";
                                        break;
                                    case 2:
                                        textoMostrar = "Usuario normal";
                                        break;
                                }

                                // 3. Creamos el item para el ComboBox
                                RolesItem rol = new RolesItem()
                                {
                                    Id = idRolDesdeBD,
                                    Nombre = textoMostrar
                                };

                                cbxRol.Items.Add(rol);
                            }
                        }
                    }
                }
                cbxRol.SelectedIndex = 0;
            }
            catch (MySqlException ex)
            {
                MostrarMensaje("Error al cargar los roles: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en el combobox de roles: " + ex.Message, true);
            }
        }


        private void FormEditarUsuarios_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            LlenarGrid();
            CargarRoles();
            CargarEstadoUsuario();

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

        private void txtCorreoU_Leave(object sender, EventArgs e)
        {
            string correoLimpio = txtCorreoU.Text.Trim();
            string patronCorreo = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";

            if (!string.IsNullOrWhiteSpace(correoLimpio))
            {
                if (!Regex.IsMatch(correoLimpio, patronCorreo))
                {
                    MostrarMensaje("Formato de correo inválido", true);
                    txtCorreoU.ForeColor = Color.Red; // Cambia el texto a rojo para alertar
                }
                else
                {
                    txtCorreoU.ForeColor = Color.Black; // Regresa a negro si es correcto
                }
            }
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            LlenarGrid(txtFiltro.Text.Trim());
        }
    }
    class DatosItem
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public override string ToString() { return Nombre; }
    }
}
