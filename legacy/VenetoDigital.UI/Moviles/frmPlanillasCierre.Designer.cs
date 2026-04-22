namespace VenetoDigital.UI.Moviles
{
    partial class frmPlanillasCierre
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPlanillasCierre));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtgListado = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.toolStripCierrePlanilla = new System.Windows.Forms.ToolStrip();
            this.btnCerrarPlanilla = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnCerrar = new System.Windows.Forms.ToolStripButton();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaApertura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Usuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalMP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalEfvoMP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalTkt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalSinTkt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalCierre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.toolStripCierrePlanilla.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtgListado);
            this.groupBox1.Location = new System.Drawing.Point(12, 28);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(705, 278);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // dtgListado
            // 
            this.dtgListado.AllowUserToAddRows = false;
            this.dtgListado.AllowUserToDeleteRows = false;
            this.dtgListado.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtgListado.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgListado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dtgListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.FechaApertura,
            this.Usuario,
            this.TotalMP,
            this.TotalEfvoMP,
            this.TotalTkt,
            this.TotalSinTkt,
            this.TotalCierre});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgListado.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgListado.Location = new System.Drawing.Point(3, 16);
            this.dtgListado.MultiSelect = false;
            this.dtgListado.Name = "dtgListado";
            this.dtgListado.ReadOnly = true;
            this.dtgListado.RowHeadersVisible = false;
            this.dtgListado.RowTemplate.Height = 20;
            this.dtgListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListado.Size = new System.Drawing.Size(699, 259);
            this.dtgListado.TabIndex = 1;
            this.dtgListado.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtgListado_KeyDown);
            // 
            // toolStripCierrePlanilla
            // 
            this.toolStripCierrePlanilla.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnCerrarPlanilla,
            this.toolStripSeparator1,
            this.btnCerrar});
            this.toolStripCierrePlanilla.Location = new System.Drawing.Point(0, 0);
            this.toolStripCierrePlanilla.Name = "toolStripCierrePlanilla";
            this.toolStripCierrePlanilla.Size = new System.Drawing.Size(729, 25);
            this.toolStripCierrePlanilla.TabIndex = 1;
            this.toolStripCierrePlanilla.Text = "toolStrip1";
            // 
            // btnCerrarPlanilla
            // 
            this.btnCerrarPlanilla.Image = global::VenetoDigital.UI.Properties.Resources._90;
            this.btnCerrarPlanilla.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnCerrarPlanilla.Name = "btnCerrarPlanilla";
            this.btnCerrarPlanilla.Size = new System.Drawing.Size(100, 22);
            this.btnCerrarPlanilla.Text = "Cerrar Planilla";
            this.btnCerrarPlanilla.Click += new System.EventHandler(this.btnCerrarPlanilla_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Image = global::VenetoDigital.UI.Properties.Resources.cerrar;
            this.btnCerrar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(59, 22);
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // Id
            // 
            this.Id.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Planilla";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Id.Width = 46;
            // 
            // FechaApertura
            // 
            this.FechaApertura.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.FechaApertura.DataPropertyName = "FechaApertura";
            this.FechaApertura.HeaderText = "Fecha Apertura";
            this.FechaApertura.Name = "FechaApertura";
            this.FechaApertura.ReadOnly = true;
            this.FechaApertura.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.FechaApertura.Width = 78;
            // 
            // Usuario
            // 
            this.Usuario.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Usuario.DataPropertyName = "Usuario";
            this.Usuario.HeaderText = "Usuario";
            this.Usuario.Name = "Usuario";
            this.Usuario.ReadOnly = true;
            this.Usuario.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TotalMP
            // 
            this.TotalMP.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.TotalMP.DataPropertyName = "TotalMP";
            this.TotalMP.HeaderText = "Total MP";
            this.TotalMP.Name = "TotalMP";
            this.TotalMP.ReadOnly = true;
            this.TotalMP.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TotalMP.Width = 51;
            // 
            // TotalEfvoMP
            // 
            this.TotalEfvoMP.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.TotalEfvoMP.DataPropertyName = "TotalEfvoMP";
            this.TotalEfvoMP.HeaderText = "Total Efvo MP";
            this.TotalEfvoMP.Name = "TotalEfvoMP";
            this.TotalEfvoMP.ReadOnly = true;
            this.TotalEfvoMP.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TotalEfvoMP.Width = 59;
            // 
            // TotalTkt
            // 
            this.TotalTkt.DataPropertyName = "TotalTkt";
            this.TotalTkt.HeaderText = "Total con tkt";
            this.TotalTkt.Name = "TotalTkt";
            this.TotalTkt.ReadOnly = true;
            this.TotalTkt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TotalTkt.Width = 55;
            // 
            // TotalSinTkt
            // 
            this.TotalSinTkt.DataPropertyName = "TotalSinTkt";
            this.TotalSinTkt.HeaderText = "Total S/tkt";
            this.TotalSinTkt.Name = "TotalSinTkt";
            this.TotalSinTkt.ReadOnly = true;
            this.TotalSinTkt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TotalSinTkt.Width = 58;
            // 
            // TotalCierre
            // 
            this.TotalCierre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.TotalCierre.DataPropertyName = "TotalCierre";
            this.TotalCierre.HeaderText = "Total Cierre";
            this.TotalCierre.Name = "TotalCierre";
            this.TotalCierre.ReadOnly = true;
            this.TotalCierre.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TotalCierre.Width = 60;
            // 
            // frmPlanillasCierre
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(729, 318);
            this.Controls.Add(this.toolStripCierrePlanilla);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPlanillasCierre";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cierre de Planillas...";
            this.Load += new System.EventHandler(this.frmPlanillas_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPlanillas_KeyDown);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.toolStripCierrePlanilla.ResumeLayout(false);
            this.toolStripCierrePlanilla.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ToolStrip toolStripCierrePlanilla;
        private System.Windows.Forms.ToolStripButton btnCerrarPlanilla;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton btnCerrar;
        private ControlesVD.GrillaStandard dtgListado;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaApertura;
        private System.Windows.Forms.DataGridViewTextBoxColumn Usuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalMP;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalEfvoMP;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalTkt;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalSinTkt;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalCierre;
    }
}