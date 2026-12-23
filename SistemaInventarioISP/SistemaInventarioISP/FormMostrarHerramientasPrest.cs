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
    public partial class FormMostrarHerramientasPrest : Form
    {
        private Timer timerMensaje;
        public FormMostrarHerramientasPrest()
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


        void ConfigurarGrid()
        {
            try
            {
                Font myfont = new Font(dgvDatos.Font, FontStyle.Bold);

                dgvDatos.ColumnCount = 6;
                dgvDatos.Rows.Clear();

                dgvDatos.Columns[0].Name = "IDasignacion";
                dgvDatos.Columns[1].Name = "Nombre";
                dgvDatos.Columns[2].Name = "Apellidos";
                dgvDatos.Columns[3].Name = "Cantidad equipos";
                dgvDatos.Columns[4].Name = "Motivo";
                dgvDatos.Columns[5].Name = "Fecha";

                dgvDatos.Columns[0].Visible = false;   // idusuario oculto

                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDatos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                dgvDatos.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatos.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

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
                    using (MySqlCommand cmd = new MySqlCommand("filtro_cambio_herramientas", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_busqueda", busqueda);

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
                                    MostrarMensaje("No se encontró el usuario", true);
                                }
                                return;
                            }

                            foreach (DataRow row in dt.Rows)
                            {
                                string fechaFormateada = row[5] == DBNull.Value ? "Sin registros"
                                   : Convert.ToDateTime(row[5]).ToString("dd/MM/yyyy");

                                dgvDatos.Rows.Add(
                                    row[0].ToString(), // idusuarios
                                    row[1].ToString(), // nombreUsuario
                                    row[2].ToString(), // apellidosUsuario
                                    row[3].ToString(),
                                    row[4].ToString(),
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
                MostrarMensaje("Error al cargar los datos de los técnicos: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en los usuarios" + ex.Message, true);
            }
        }

        private void FormMostrarHerramientasPrest_Load(object sender, EventArgs e)
        {
            txtFiltro.Focus();
            ConfigurarGrid();
            LlenarGrid();
            dtpFechaFiltro.Checked = false;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow == null)
            {
                MostrarMensaje("Seleccione un registro", true);
                return;
            }

            int idAsignacion = Convert.ToInt32(
              dgvDatos.CurrentRow.Cells["IDasignacion"].Value
          );
            FormEditarPrestHerramienta frm = new FormEditarPrestHerramienta(idAsignacion);
            frm.ShowDialog(this);
            frm.Owner = this;
            LlenarGrid();
        }

        private void AplicarFiltros()
        {
            DateTime? fechaSeleccionada = dtpFechaFiltro.Checked ? dtpFechaFiltro.Value : (DateTime?)null;

            LlenarGrid(txtFiltro.Text, fechaSeleccionada);
        }

        private void dtpFechaFiltro_ValueChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }
    }
}
