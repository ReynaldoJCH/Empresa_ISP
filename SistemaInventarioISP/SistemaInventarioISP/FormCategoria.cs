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
    public partial class FormCategoria : Form
    {
        private Timer timerMensaje;
        public FormCategoria()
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
                Font myfont = new Font(dgvDatosProductos.Font, FontStyle.Bold);

                dgvDatosProductos.ColumnCount = 6;
                dgvDatosProductos.Rows.Clear();

                dgvDatosProductos.Columns[0].Name = "IDproductos";
                dgvDatosProductos.Columns[1].Name = "Código";
                dgvDatosProductos.Columns[2].Name = "Nombre";
                dgvDatosProductos.Columns[3].Name = "Marca";
                dgvDatosProductos.Columns[4].Name = "Modelo";
                dgvDatosProductos.Columns[5].Name = "Cantidad";

                dgvDatosProductos.Columns[0].Visible = false;

                dgvDatosProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDatosProductos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                dgvDatosProductos.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatosProductos.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatosProductos.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatosProductos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatosProductos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dgvDatosProductos.ColumnHeadersHeight = 50;
                dgvDatosProductos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatosProductos.ColumnHeadersDefaultCellStyle.Font = myfont;
                dgvDatosProductos.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al configurar el grid: " + ex.Message, true);
            }
        }

        void CargarDatosGrid(string procedimientoAlmacenado, string textoEtiqueta, string busqueda = "")
        {
            try
            {
                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand(procedimientoAlmacenado, conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_encontrar", busqueda);

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvDatosProductos.Rows.Clear();

                            int totalGeneral = 0;

                            if (dt.Rows.Count == 0)
                            {
                                lblCantidadTotal.Text = textoEtiqueta + "0";
                                MostrarMensaje("Producto no encontrado", true);
                                return;
                            }

                            foreach (DataRow row in dt.Rows)
                            {
                                int cantidadFila = Convert.ToInt32(row[5]);
                                totalGeneral += cantidadFila;

                                dgvDatosProductos.Rows.Add(
                                    row[0].ToString(),
                                    row[1].ToString(),
                                    row[2].ToString(),
                                    row[3].ToString(),
                                    row[4].ToString(),
                                    cantidadFila.ToString()
                                );
                            }

                            lblCantidadTotal.Text = textoEtiqueta + totalGeneral.ToString();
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
                MostrarMensaje("Error al procesar los datos: " + ex.Message, true);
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

        private void FiltrarTabla(string textoBusqueda = "")
        {
            DatosItem itemSeleccionado = cbxTipoMovimiento.SelectedItem as DatosItem;

            if (itemSeleccionado != null)
            {
                switch (itemSeleccionado.Id)
                {
                    case 0: 
                        dgvDatosProductos.Rows.Clear();
                        lblCantidadTotal.Text = "Cantidad: 0";
                        break;

                    case 1: 
                        CargarDatosGrid("mostrar_suma_productos", "Cantidad ingresada: ", textoBusqueda);
                        break;

                    case 2:
                        CargarDatosGrid("total_productos", "Cantidad dada de salida: ", textoBusqueda);
                        break;
                }
            }
        }

        private void CargarComboMovimientos()
        {
            cbxTipoMovimiento.Items.Clear();

            cbxTipoMovimiento.Items.Add(new DatosItem { Id = 1, Nombre = "Mostrar Entradas" });
            cbxTipoMovimiento.Items.Add(new DatosItem { Id = 2, Nombre = "Mostrar Salidas" });

            cbxTipoMovimiento.SelectedIndex = 0;
        }

        private void FormCategoria_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarComboMovimientos();
        }

        private void cbxTipoMovimiento_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarTabla();
        }
    }
}
