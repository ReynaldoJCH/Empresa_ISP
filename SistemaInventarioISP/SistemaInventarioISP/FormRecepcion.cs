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
    public partial class FormRecepcion : Form
    {
        private Timer timerMensaje;
        public FormRecepcion()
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

        private void tsbAjusteRecepcion_Click(object sender, EventArgs e)
        {
            FormEditarRecepcion frmp = new FormEditarRecepcion();
            frmp.ShowDialog(this);
            frmp.Owner = this;
        }

        private void cbxManual_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxManual.Checked)
            {
                txtCodigoBarra.Enabled = false;
                txtCodigoBarra.Clear();
                label7.Enabled = false;

                txtMarcaoNombre.Enabled = true;
                txtMarcaoNombre.Focus(); // Mueve el cursor automáticamente al campo del Nombre
                label9.Enabled = true;
            }
            else
            {
                txtMarcaoNombre.Enabled = false;
                txtMarcaoNombre.Clear();
                label9.Enabled = false;

                txtCodigoBarra.Enabled = true;
                txtCodigoBarra.Focus(); // Devuelve el cursor al campo de codigo de barra
                label7.Enabled = true;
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

        void MostrarInformacionProducto(string busqueda = "")
        {
            try
            {
                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("filtracion_productos_recep", conexion))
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
                            txtMarca.Text = row["marca"].ToString();
                            txtNombreProducto.Text = row["Nombre"].ToString();
                            txtModelo.Text = row["modelo"].ToString();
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
            if (cbxProveedor.SelectedIndex == 0)
            {
                MostrarMensaje("Debe seleccionar una proveedor", true);
                cbxProveedor.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtObservacion, txtCantidad,
                txtID, txtCodigoBarra, txtNombreProducto,txtModelo,txtMarca,txtMarcaoNombre
            };
            foreach (TextBox txt in campos)
            {
                txt.Clear();
            }
            cbxProveedor.SelectedIndex = 0;
        }

        private void LimpiarCamposBusqueda()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtID,txtCodigoBarra, txtModelo,
                txtMarcaoNombre,txtMarca,txtNombreProducto
            };
            foreach (TextBox txt in campos)
            {
                txt.Clear();
            }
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
                    using (MySqlCommand cmd = new MySqlCommand("insertar_entrada_productos", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_idProducto", IDproducto);
                        cmd.Parameters.AddWithValue("p_Cantidad", Cantidad);
                        cmd.Parameters.AddWithValue("p_idProveedores", idProveedor);
                        cmd.Parameters.AddWithValue("p_observacion", comentario);

                        cmd.ExecuteNonQuery();
                    }
                }
                MostrarMensaje("Recepción realizada correctamente");
                LimpiarCampos();
            }
            catch (MySqlException ex)
            {
                MostrarMensaje("Error al guardar: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en los campos: " + ex.Message, true);
            }
        }

        private void FormRecepcion_Load(object sender, EventArgs e)
        {
            MostrarInformacionProducto();
            CargarProveedores();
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

                            cbxProveedor.Items.Clear(); 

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
                MostrarMensaje("Error al cargar los proveedores: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en el combobox: " + ex.Message, true);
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
    }
}
