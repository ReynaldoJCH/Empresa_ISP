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
    public partial class FormUsuarios : Form
    {
        private Timer timerMensaje;
        public FormUsuarios()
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
            txtTelefono.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals; // Solo da los números al leer .Text

            txtTelefono.ShortcutsEnabled = false; // Desactiva Ctrl+C, Ctrl+V, etc.
            txtTelefono.ContextMenuStrip = new ContextMenuStrip(); // Quita el menú del clic derecho
        }

        private void tsbEditarUsuarios_Click(object sender, EventArgs e)
        {
            FormEditarUsuarios frmp = new FormEditarUsuarios();
            frmp.ShowDialog(this);
            frmp.Owner = this;
        }

        private bool ValidarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtNumeroControl, txtNombre, txtApellidos, txtContrasena,txtCorreo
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

            string email = txtCorreo.Text.Trim();
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            if (!Regex.IsMatch(email, pattern))
            {
                txtCorreo.Focus();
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

            return true;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;
            // 3. Ejecutar la inserción
            try
            {
                RolesItem rolSeleccionado = (RolesItem)cbxRol.SelectedItem;
                int idRol = rolSeleccionado.Id;
                string nombreUsuario = txtNombre.Text.Trim();
                string apellidoUsuario = txtApellidos.Text.Trim();
                string numeroControl = txtNumeroControl.Text.Trim();
                string telefonoUsuario = txtTelefono.Text.Trim();
                string correoUsuario = txtCorreo.Text.Trim();
                string contrasenaUsuario = txtContrasena.Text.Trim();

                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("agregar_usuarios", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_numeroControl", numeroControl);
                        cmd.Parameters.AddWithValue("p_nombreU", nombreUsuario);
                        cmd.Parameters.AddWithValue("p_apellidosU", apellidoUsuario);
                        cmd.Parameters.AddWithValue("p_contrasenaU", contrasenaUsuario);
                        cmd.Parameters.AddWithValue("p_correoU", correoUsuario);
                        cmd.Parameters.AddWithValue("p_telefonoU", telefonoUsuario);
                        cmd.Parameters.AddWithValue("p_idRol", idRol);

                        cmd.ExecuteNonQuery();


                    }
                }
                MostrarMensaje("Asesor actualizado correctamente");
                LimpiarCampos();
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

        private void LimpiarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtNumeroControl,txtNombre, txtApellidos,
                txtCorreo, txtContrasena
            };
            foreach (TextBox txt in campos)
            {
                txt.Clear();
            }
            txtTelefono.Clear();
            cbxRol.SelectedIndex = 0;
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

        private void FormUsuarios_Load(object sender, EventArgs e)
        {
            txtNumeroControl.Focus();
            CargarRoles();

            txtTelefono.Text = "";
            txtTelefono.SelectionStart = 0;
          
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

        private void txtTelefono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift && e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Space)
            {
                e.SuppressKeyPress = true;
                MostrarMensaje("Solo se aceptan números", true);
            }
        }

        private void txtTelefono_MouseClick(object sender, MouseEventArgs e)
        {
            int posicionLimpia = txtTelefono.Text.Length;

            if (txtTelefono.SelectionStart > posicionLimpia)
            {
                txtTelefono.SelectionStart = posicionLimpia;
            }
        }

        private void txtCorreo_Leave(object sender, EventArgs e)
        {
            string correoLimpio = txtCorreo.Text.Trim();
            string patronCorreo = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";

            if (!string.IsNullOrWhiteSpace(correoLimpio))
            {
                if (!Regex.IsMatch(correoLimpio, patronCorreo))
                {
                    MostrarMensaje("Formato de correo inválido", true);
                    txtCorreo.ForeColor = Color.Red; // Cambia el texto a rojo para alertar
                }
                else
                {
                    txtCorreo.ForeColor = Color.Black; // Regresa a negro si es correcto
                }
            }
        }

        private void txtTelefono_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.Shift && e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Space)
            {
                e.SuppressKeyPress = true;
                MostrarMensaje("Solo se aceptan números", true);
            }
        }

        private void txtTelefono_KeyPress_1(object sender, KeyPressEventArgs e)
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

        private void txtTelefono_MouseClick_1(object sender, MouseEventArgs e)
        {
            int posicionLimpia = txtTelefono.Text.Length;

            if (txtTelefono.SelectionStart > posicionLimpia)
            {
                txtTelefono.SelectionStart = posicionLimpia;
            }
        }
    }
    public class RolesItem
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        // Sobrescribir ToString() asegura que el ComboBox dibuje la propiedad 'Nombre' en la interfaz
        public override string ToString()
        {
            return Nombre;
        }
    }
}
