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
    public partial class FormProductos : Form
    {
        private Timer timerMensaje;
        public FormProductos()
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

        private void tsbEditarProductos_Click(object sender, EventArgs e)
        {
            FormEditarProductos frmp = new FormEditarProductos();
            frmp.ShowDialog(this);
            frmp.Owner = this;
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

        private void FormProductos_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            CargarTipoUnidad();
        }

        private void LimpiarCampos()
        {
            List<TextBox> campos = new List<TextBox>()
            {
                txtCodigoBarra, txtNombreProducto,txtMarcaProducto, txtModeloProducto
            };
            foreach (TextBox txt in campos)
            {
                txt.Clear();
            }
            cbxCategoria.SelectedIndex = 0;
            cbxTipoUnidad.SelectedIndex = 0;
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
                MostrarMensaje("Debe seleccionar una categoría", true);
                cbxCategoria.Focus();
                return false;
            }

            if (cbxTipoUnidad.SelectedIndex == 0)
            {
                MostrarMensaje("Debe seleccionar un tipo de unidad", true);
                cbxTipoUnidad.Focus();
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
                DatosItem tipoUnidadSeleccionado = (DatosItem)cbxTipoUnidad.SelectedItem;
                int idTipoUnidad = tipoUnidadSeleccionado.Id;
                DatosItem categoriaSeleccionada = (DatosItem)cbxCategoria.SelectedItem;
                int idCategoria = categoriaSeleccionada.Id;
                string codigoBarra = txtCodigoBarra.Text.Trim();
                string marca = txtMarcaProducto.Text.Trim();
                string nombreProducto = txtNombreProducto.Text.Trim();
                string modelo = txtModeloProducto.Text.Trim();

                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("agregarProductos", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_codigoBarra", codigoBarra);
                        cmd.Parameters.AddWithValue("p_marcaProducto", marca);
                        cmd.Parameters.AddWithValue("p_nombreProducto", nombreProducto);
                        cmd.Parameters.AddWithValue("p_modeloProducto", modelo);
                        cmd.Parameters.AddWithValue("p_categoriaProducto", idCategoria);
                        cmd.Parameters.AddWithValue("p_tipoUnidadProducto", idTipoUnidad);

                        cmd.ExecuteNonQuery();
                    }
                }
                MostrarMensaje("Equipo agregado correctamente");
                LimpiarCampos();
            }
            catch (MySqlException ex)
            {
                MostrarMensaje("Error al guardar el equipo: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en los campos: " + ex.Message, true);
            }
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
                                Nombre = "Seleccione una categoría"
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

                            cbxTipoUnidad.Items.Clear(); 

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
                MostrarMensaje("Error al cargar los tipo de unidades: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en el combobox: " + ex.Message, true);
            }
        }


    }
}
