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
    public partial class Form1 : Form
    {
        private Timer timerMensaje;
        public Form1()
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


        private bool ValidarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtContrasenaU, txtCorreoU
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

            return true;
        }


        private void btnInicioSesion_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;
            try
            {
                string contrasenaUsuario = txtContrasenaU.Text.Trim();
                string correoUsuario = txtCorreoU.Text.Trim();

                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("inicio_sesion", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("contraU", contrasenaUsuario);
                        cmd.Parameters.AddWithValue("correoU", correoUsuario);

                        MySqlParameter pRes = new MySqlParameter("resultado", MySqlDbType.Int32);
                        pRes.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(pRes);

                        cmd.ExecuteNonQuery();

                        int estadoRol = 0;

                        if (pRes.Value != DBNull.Value)
                        {
                            estadoRol = Convert.ToInt32(pRes.Value);
                        }

                        if (estadoRol == 1 || estadoRol == 2)
                        {
                            this.Hide();
                            FormPrincipal frmp = new FormPrincipal(estadoRol);

                            frmp.Owner = this;
                            frmp.ShowDialog();
                        }
                        else if (estadoRol == 3)
                        {
                            MostrarMensaje("La cuenta esta desactivada", true);
                        }
                        else
                        {
                            MostrarMensaje("Verifique que los datos sean correctos", true);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MostrarMensaje("Error al iniciar sesion: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en los campos: " + ex.Message, true);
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

        private void Form1_Load(object sender, EventArgs e)
        {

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

        private void chbMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        {
            txtContrasenaU.UseSystemPasswordChar = !chbMostrarContrasena.Checked;
        }
    }
}
