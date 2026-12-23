namespace SistemaInventarioISP
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbUsuarios = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbTrabajadores = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbRecepcion = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAsignarEquipo = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbCategoria = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbEquipos = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbHerramientas = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.dgvDatosUsuarios = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.dtpFechaFiltro = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.txtBuscarU = new System.Windows.Forms.TextBox();
            this.toolStrip1.SuspendLayout();
            this.panelContenedor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatosUsuarios)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(35, 35);
            this.toolStrip1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbUsuarios,
            this.toolStripSeparator1,
            this.tsbTrabajadores,
            this.toolStripSeparator2,
            this.tsbRecepcion,
            this.toolStripSeparator3,
            this.tsbAsignarEquipo,
            this.toolStripSeparator4,
            this.tsbCategoria,
            this.toolStripSeparator5,
            this.tsbEquipos,
            this.toolStripSeparator9,
            this.tsbHerramientas,
            this.toolStripSeparator8});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1146, 59);
            this.toolStrip1.TabIndex = 101;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbUsuarios
            // 
            this.tsbUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tsbUsuarios.Image = ((System.Drawing.Image)(resources.GetObject("tsbUsuarios.Image")));
            this.tsbUsuarios.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbUsuarios.Name = "tsbUsuarios";
            this.tsbUsuarios.Size = new System.Drawing.Size(68, 56);
            this.tsbUsuarios.Text = "Usuarios";
            this.tsbUsuarios.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbUsuarios.ToolTipText = "Agregar Usuarios";
            this.tsbUsuarios.Click += new System.EventHandler(this.tsbUsuarios_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 59);
            // 
            // tsbTrabajadores
            // 
            this.tsbTrabajadores.Image = ((System.Drawing.Image)(resources.GetObject("tsbTrabajadores.Image")));
            this.tsbTrabajadores.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbTrabajadores.Name = "tsbTrabajadores";
            this.tsbTrabajadores.Size = new System.Drawing.Size(68, 56);
            this.tsbTrabajadores.Text = "Técnicos";
            this.tsbTrabajadores.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbTrabajadores.Click += new System.EventHandler(this.tsbTrabajadores_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 59);
            // 
            // tsbRecepcion
            // 
            this.tsbRecepcion.Image = ((System.Drawing.Image)(resources.GetObject("tsbRecepcion.Image")));
            this.tsbRecepcion.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbRecepcion.Name = "tsbRecepcion";
            this.tsbRecepcion.Size = new System.Drawing.Size(78, 56);
            this.tsbRecepcion.Text = "Recepción";
            this.tsbRecepcion.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbRecepcion.Click += new System.EventHandler(this.tsbRecepcion_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 59);
            // 
            // tsbAsignarEquipo
            // 
            this.tsbAsignarEquipo.Image = ((System.Drawing.Image)(resources.GetObject("tsbAsignarEquipo.Image")));
            this.tsbAsignarEquipo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbAsignarEquipo.Name = "tsbAsignarEquipo";
            this.tsbAsignarEquipo.Size = new System.Drawing.Size(103, 56);
            this.tsbAsignarEquipo.Text = "Asignar equipo";
            this.tsbAsignarEquipo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbAsignarEquipo.Click += new System.EventHandler(this.tsbAsignarEquipo_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 59);
            // 
            // tsbCategoria
            // 
            this.tsbCategoria.Image = ((System.Drawing.Image)(resources.GetObject("tsbCategoria.Image")));
            this.tsbCategoria.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbCategoria.Name = "tsbCategoria";
            this.tsbCategoria.Size = new System.Drawing.Size(70, 56);
            this.tsbCategoria.Text = "Inventario";
            this.tsbCategoria.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbCategoria.ToolTipText = "Categoria";
            this.tsbCategoria.Click += new System.EventHandler(this.tsbCategoria_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 59);
            // 
            // tsbEquipos
            // 
            this.tsbEquipos.Image = ((System.Drawing.Image)(resources.GetObject("tsbEquipos.Image")));
            this.tsbEquipos.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbEquipos.Name = "tsbEquipos";
            this.tsbEquipos.Size = new System.Drawing.Size(62, 56);
            this.tsbEquipos.Text = "Equipos";
            this.tsbEquipos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbEquipos.Click += new System.EventHandler(this.tsbEquipos_Click);
            // 
            // toolStripSeparator9
            // 
            this.toolStripSeparator9.Name = "toolStripSeparator9";
            this.toolStripSeparator9.Size = new System.Drawing.Size(6, 59);
            // 
            // tsbHerramientas
            // 
            this.tsbHerramientas.Image = ((System.Drawing.Image)(resources.GetObject("tsbHerramientas.Image")));
            this.tsbHerramientas.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbHerramientas.Name = "tsbHerramientas";
            this.tsbHerramientas.Size = new System.Drawing.Size(135, 56);
            this.tsbHerramientas.Text = "Control herramientas";
            this.tsbHerramientas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbHerramientas.Click += new System.EventHandler(this.tsbHerramientas_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 59);
            // 
            // panelContenedor
            // 
            this.panelContenedor.Controls.Add(this.lblMensaje);
            this.panelContenedor.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelContenedor.Location = new System.Drawing.Point(0, 403);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(1146, 58);
            this.panelContenedor.TabIndex = 103;
            this.panelContenedor.Visible = false;
            // 
            // lblMensaje
            // 
            this.lblMensaje.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMensaje.BackColor = System.Drawing.Color.Transparent;
            this.lblMensaje.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMensaje.Location = new System.Drawing.Point(0, -8);
            this.lblMensaje.Margin = new System.Windows.Forms.Padding(0);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(1146, 66);
            this.lblMensaje.TabIndex = 92;
            this.lblMensaje.Text = "x";
            this.lblMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMensaje.Visible = false;
            // 
            // dgvDatosUsuarios
            // 
            this.dgvDatosUsuarios.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDatosUsuarios.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDatosUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatosUsuarios.Location = new System.Drawing.Point(12, 133);
            this.dgvDatosUsuarios.Name = "dgvDatosUsuarios";
            this.dgvDatosUsuarios.ReadOnly = true;
            this.dgvDatosUsuarios.Size = new System.Drawing.Size(1123, 249);
            this.dgvDatosUsuarios.TabIndex = 161;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(808, 82);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(111, 18);
            this.label7.TabIndex = 175;
            this.label7.Text = "Filtrar por fecha";
            // 
            // dtpFechaFiltro
            // 
            this.dtpFechaFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dtpFechaFiltro.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFechaFiltro.Location = new System.Drawing.Point(811, 103);
            this.dtpFechaFiltro.Name = "dtpFechaFiltro";
            this.dtpFechaFiltro.ShowCheckBox = true;
            this.dtpFechaFiltro.Size = new System.Drawing.Size(323, 24);
            this.dtpFechaFiltro.TabIndex = 174;
            this.dtpFechaFiltro.ValueChanged += new System.EventHandler(this.dtpFechaFiltro_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(9, 82);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(429, 18);
            this.label6.TabIndex = 173;
            this.label6.Text = "Escriba los nombres, apellidos o número de control del usuario:";
            // 
            // txtBuscarU
            // 
            this.txtBuscarU.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscarU.Location = new System.Drawing.Point(12, 104);
            this.txtBuscarU.Name = "txtBuscarU";
            this.txtBuscarU.Size = new System.Drawing.Size(764, 24);
            this.txtBuscarU.TabIndex = 172;
            this.txtBuscarU.TextChanged += new System.EventHandler(this.txtBuscarU_TextChanged);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1146, 461);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dtpFechaFiltro);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtBuscarU);
            this.Controls.Add(this.dgvDatosUsuarios);
            this.Controls.Add(this.panelContenedor);
            this.Controls.Add(this.toolStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Principal";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormPrincipal_FormClosed);
            this.Load += new System.EventHandler(this.FormPrincipal_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.panelContenedor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatosUsuarios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        internal System.Windows.Forms.ToolStripButton tsbUsuarios;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbTrabajadores;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tsbRecepcion;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton tsbAsignarEquipo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton tsbCategoria;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripButton tsbEquipos;
        private System.Windows.Forms.ToolStripButton tsbHerramientas;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
        private System.Windows.Forms.DataGridView dgvDatosUsuarios;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtpFechaFiltro;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtBuscarU;
    }
}