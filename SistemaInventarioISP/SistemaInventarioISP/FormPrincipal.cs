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
    public partial class FormPrincipal : Form
    {
        private Timer timerMensaje;

        private int rolUsuario;
        public FormPrincipal(int rol)
        {
            InitializeComponent();

            this.rolUsuario = rol;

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
                Font myfont = new Font(dgvDatosUsuarios.Font, FontStyle.Bold);

                dgvDatosUsuarios.ColumnCount = 7;
                dgvDatosUsuarios.Rows.Clear();

                dgvDatosUsuarios.Columns[0].Name = "IDusuario";
                dgvDatosUsuarios.Columns[1].Name = "Número Control";
                dgvDatosUsuarios.Columns[2].Name = "Nombres";
                dgvDatosUsuarios.Columns[3].Name = "Apellidos";
                dgvDatosUsuarios.Columns[4].Name = "Rol";
                dgvDatosUsuarios.Columns[5].Name = "Estado";
                dgvDatosUsuarios.Columns[6].Name = "Sesion";


                dgvDatosUsuarios.Columns[0].Visible = false;   // idusuario oculto

                dgvDatosUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDatosUsuarios.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                dgvDatosUsuarios.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatosUsuarios.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDatosUsuarios.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatosUsuarios.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatosUsuarios.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatosUsuarios.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dgvDatosUsuarios.ColumnHeadersHeight = 50;
                dgvDatosUsuarios.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDatosUsuarios.ColumnHeadersDefaultCellStyle.Font = myfont;
                dgvDatosUsuarios.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al configurar el grid: " + ex.Message, true);
            }
        }


        private void AplicarFiltros()
        {
            // Si la palomita del DateTimePicker está marcada, toma la fecha; si no, manda null
            DateTime? fechaSeleccionada = dtpFechaFiltro.Checked ? dtpFechaFiltro.Value : (DateTime?)null;

            LlenarGrid(txtBuscarU.Text, fechaSeleccionada);
        }


        void LlenarGrid(string busqueda = "", DateTime? fechaFiltro = null)
        {
            try
            {
                using (MySqlConnection conexion = new Conexion().ConexionBD())
                {
                    using (MySqlCommand cmd = new MySqlCommand("mostrar_inicio_sesion", conexion))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_encontrar", busqueda);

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
                            dgvDatosUsuarios.Rows.Clear();



                            if (dt.Rows.Count == 0)
                            {
                                MostrarMensaje("No se encontro el usuario", true);
                                return;
                            }
                            foreach (DataRow row in dt.Rows)
                            {
                                string fechaFormateada = row[6] == DBNull.Value ? "Sin registros" 
                                    : Convert.ToDateTime(row[6]).ToString("dd/MM/yyyy");

                                dgvDatosUsuarios.Rows.Add(
                                    row[0].ToString(), // idusuarios
                                    row[1].ToString(), // nombreUsuario
                                    row[2].ToString(), // apellidosUsuario
                                    row[3].ToString(), // idusuarios
                                    row[4].ToString(), // nombreUsuario
                                    row[5].ToString(),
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
                MostrarMensaje("Error al cargar a los usuarios: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error en los datos datos de los usuarios: " + ex.Message, true);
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

        private void tsbUsuarios_Click(object sender, EventArgs e)
        {
            FormUsuarios frmu = new FormUsuarios();
            frmu.ShowDialog(this);
            frmu.Owner = this;
        }

        private void tsbTrabajadores_Click(object sender, EventArgs e)
        {
            FormTrabajadores frmt = new FormTrabajadores();
            frmt.ShowDialog(this);
            frmt.Owner = this;
        }

        private void tsbRecepcion_Click(object sender, EventArgs e)
        {
            FormRecepcion frmr = new FormRecepcion();
            frmr.ShowDialog(this);
            frmr.Owner = this;
        }

        private void tsbAsignarEquipo_Click(object sender, EventArgs e)
        {
            FormAsignarProductos frmp = new FormAsignarProductos();
            frmp.ShowDialog(this);
            frmp.Owner = this;
        }

        private void tsbEquipos_Click(object sender, EventArgs e)
        {
            FormProductos frmp = new FormProductos();
            frmp.ShowDialog(this);
            frmp.Owner = this;
        }

        private void tsbHerramientas_Click(object sender, EventArgs e)
        {
            FormAsignarHerramientas frmh = new FormAsignarHerramientas();
            frmh.ShowDialog(this);
            frmh.Owner = this;
        }

        private void FormPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); // Cierra toda la aplicación
        }

        private void tsbCategoria_Click(object sender, EventArgs e)
        {
            FormCategoria frmp = new FormCategoria();
            frmp.ShowDialog(this);
            frmp.Owner = this;
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            LlenarGrid();
            AplicarPermisos();
            dtpFechaFiltro.Checked = false;
        }

        private void AplicarPermisos()
        {
            if (rolUsuario == 1) // Administrador
            {
                // Todos los botones habilitados
                tsbAsignarEquipo.Enabled = true;
                tsbTrabajadores.Enabled = true;
                tsbRecepcion.Enabled = true;
                tsbUsuarios.Enabled = true;
                tsbCategoria.Enabled = true;
                tsbEquipos.Enabled = true;
                tsbHerramientas.Enabled = true;

            }
            else if (rolUsuario == 2) // Usuario Normal
            {
                // Opción A: Deshabilitar botones
                tsbAsignarEquipo.Enabled = false;
                tsbTrabajadores.Enabled = false;
                tsbUsuarios.Enabled = false;
                tsbEquipos.Enabled = false;
                tsbCategoria.Enabled = false;
                tsbHerramientas.Enabled = false;
                // Opción B: Ocultar botones (si prefieres que no se vean en la pantalla)
                // btnUsuarios.Visible = false;
                // btnConfiguracion.Visible = false;
            }
        }

        private void txtBuscarU_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void dtpFechaFiltro_ValueChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }
    }
}
