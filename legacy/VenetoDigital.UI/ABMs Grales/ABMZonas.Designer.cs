namespace VenetoDigital.UI
{
    partial class ABMZonas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ABMZonas));
            this.ptbImagen = new System.Windows.Forms.PictureBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.botonBarraAgregar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraEditar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraEliminar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraImprimir = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.botonBarraBuscar = new System.Windows.Forms.ToolStripButton();
            this.txtTextoBusqueda = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dtgListado = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nota = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.ptbImagen)).BeginInit();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.SuspendLayout();
            // 
            // ptbImagen
            // 
            this.ptbImagen.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ptbImagen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ptbImagen.ErrorImage = global::VenetoDigital.UI.Properties.Resources.SinImagen;
            this.ptbImagen.InitialImage = global::VenetoDigital.UI.Properties.Resources.Cargando;
            this.ptbImagen.Location = new System.Drawing.Point(0, 0);
            this.ptbImagen.Name = "ptbImagen";
            this.ptbImagen.Size = new System.Drawing.Size(388, 448);
            this.ptbImagen.TabIndex = 11;
            this.ptbImagen.TabStop = false;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.botonBarraAgregar,
            this.botonBarraEditar,
            this.botonBarraEliminar,
            this.botonBarraImprimir,
            this.toolStripSeparator1,
            this.botonBarraBuscar,
            this.txtTextoBusqueda,
            this.toolStripSeparator3});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(992, 25);
            this.toolStrip1.TabIndex = 12;
            this.toolStrip1.TabStop = true;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // botonBarraAgregar
            // 
            this.botonBarraAgregar.Image = global::VenetoDigital.UI.Properties.Resources._90;
            this.botonBarraAgregar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraAgregar.Name = "botonBarraAgregar";
            this.botonBarraAgregar.Size = new System.Drawing.Size(92, 22);
            this.botonBarraAgregar.Text = "Agregar (F2)";
            this.botonBarraAgregar.Click += new System.EventHandler(this.botonBarraAgregar_Click);
            // 
            // botonBarraEditar
            // 
            this.botonBarraEditar.Image = global::VenetoDigital.UI.Properties.Resources._47;
            this.botonBarraEditar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraEditar.Name = "botonBarraEditar";
            this.botonBarraEditar.Size = new System.Drawing.Size(101, 22);
            this.botonBarraEditar.Text = "Modificar (F4)";
            this.botonBarraEditar.Click += new System.EventHandler(this.botonBarraEditar_Click);
            // 
            // botonBarraEliminar
            // 
            this.botonBarraEliminar.Image = global::VenetoDigital.UI.Properties.Resources._258;
            this.botonBarraEliminar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraEliminar.Name = "botonBarraEliminar";
            this.botonBarraEliminar.Size = new System.Drawing.Size(93, 22);
            this.botonBarraEliminar.Text = "Eliminar (F6)";
            this.botonBarraEliminar.Click += new System.EventHandler(this.botonBarraEliminar_Click);
            // 
            // botonBarraImprimir
            // 
            this.botonBarraImprimir.Image = global::VenetoDigital.UI.Properties.Resources._76;
            this.botonBarraImprimir.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraImprimir.Name = "botonBarraImprimir";
            this.botonBarraImprimir.Size = new System.Drawing.Size(73, 22);
            this.botonBarraImprimir.Text = "Imprimir";
            this.botonBarraImprimir.Click += new System.EventHandler(this.botonBarraImprimir_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // botonBarraBuscar
            // 
            this.botonBarraBuscar.Image = global::VenetoDigital.UI.Properties.Resources.BUSCAR;
            this.botonBarraBuscar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraBuscar.Name = "botonBarraBuscar";
            this.botonBarraBuscar.Size = new System.Drawing.Size(62, 22);
            this.botonBarraBuscar.Text = "Buscar";
            this.botonBarraBuscar.Click += new System.EventHandler(this.botonBarraBuscar_Click);
            // 
            // txtTextoBusqueda
            // 
            this.txtTextoBusqueda.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTextoBusqueda.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTextoBusqueda.Name = "txtTextoBusqueda";
            this.txtTextoBusqueda.Size = new System.Drawing.Size(200, 25);
            this.txtTextoBusqueda.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTextoBusqueda_KeyDown);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 25);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dtgListado);
            this.splitContainer1.Panel1MinSize = 600;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.ptbImagen);
            this.splitContainer1.Size = new System.Drawing.Size(992, 448);
            this.splitContainer1.SplitterDistance = 600;
            this.splitContainer1.TabIndex = 13;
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
            this.Nombre,
            this.Nota});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgListado.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgListado.Location = new System.Drawing.Point(0, 0);
            this.dtgListado.MultiSelect = false;
            this.dtgListado.Name = "dtgListado";
            this.dtgListado.ReadOnly = true;
            this.dtgListado.RowHeadersVisible = false;
            this.dtgListado.RowTemplate.Height = 20;
            this.dtgListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListado.Size = new System.Drawing.Size(600, 448);
            this.dtgListado.TabIndex = 10;
            this.dtgListado.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgListado_CellClick);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Id.Visible = false;
            this.Id.Width = 22;
            // 
            // Nombre
            // 
            this.Nombre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Nombre.DataPropertyName = "Nombre";
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            this.Nombre.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Nombre.Width = 50;
            // 
            // Nota
            // 
            this.Nota.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Nota.DataPropertyName = "Nota";
            this.Nota.HeaderText = "Nota";
            this.Nota.Name = "Nota";
            this.Nota.ReadOnly = true;
            this.Nota.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ABMZonas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 473);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.toolStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ABMZonas";
            this.Text = "Zonas";
            this.Load += new System.EventHandler(this.ABMZonas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ptbImagen)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ControlesVD.GrillaStandard dtgListado;
        private System.Windows.Forms.PictureBox ptbImagen;
        protected System.Windows.Forms.ToolStrip toolStrip1;
        protected System.Windows.Forms.ToolStripButton botonBarraAgregar;
        protected System.Windows.Forms.ToolStripButton botonBarraEditar;
        protected System.Windows.Forms.ToolStripButton botonBarraEliminar;
        private System.Windows.Forms.ToolStripButton botonBarraImprimir;
        protected System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton botonBarraBuscar;
        public System.Windows.Forms.ToolStripTextBox txtTextoBusqueda;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nota;
    }
}