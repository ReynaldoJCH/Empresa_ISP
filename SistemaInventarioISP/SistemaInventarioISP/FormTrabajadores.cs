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
    public partial class FormTrabajadores : Form
    {
        private Timer timerMensaje;
        public FormTrabajadores()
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
                txtNumeroControl,txtNombres, txtApellidos,
                txtCorreo
            };
            foreach (TextBox txt in campos)
            {
                txt.Clear();
            }
            txtTelefono.Clear();
        }

        private bool ValidarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtNumeroControl, txtNombres, txtApellidos,txtCorreo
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

            return true;
        }

        private void tsbEditarTrabajadores_Click(object sender, EventArgs e)
        {
            FormEditarTrabajadores frmp = new FormEditarTrabajadores();
            frmp.ShowDialog(this);
            frmp.Owner = this;
        }

        private void FormTrabajadores_Load(object sender, EventArgs e)
        {
       
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;
            // 3. Ejecutar la inserción
            try
            {
                string nombreUsuario = txtNombres.Text.Trim();
                string apellidoUsuario = txtApellidos.Text.Trim();
                string numeroControl = txtNumeroControl.Text.Trim();
                string telefonoUsuario = txtTelefono.Text.Trim();
                string correoUsuario = txtCorreo.Text.Trim();

                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("agregar_Trabajador", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_numeroT", numeroControl);
                        cmd.Parameters.AddWithValue("p_nombreT", nombreUsuario);
                        cmd.Parameters.AddWithValue("p_apellidosT", apellidoUsuario);
                        cmd.Parameters.AddWithValue("p_correoT", correoUsuario);
                        cmd.Parameters.AddWithValue("p_telefonoT", telefonoUsuario);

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
