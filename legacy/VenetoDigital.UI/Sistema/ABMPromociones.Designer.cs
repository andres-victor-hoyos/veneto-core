namespace VenetoDigital.UI.ABMs_Grales
{
    partial class ABMPromociones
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.botonBarraAgregar = new System.Windows.Forms.ToolStripButton();
            this.botonBarraEditar = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.botonBarraBuscar = new System.Windows.Forms.ToolStripButton();
            this.txtTextoBusqueda = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.panelInformacion = new System.Windows.Forms.Panel();
            this.dtgListado = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.chBoxVigentes = new System.Windows.Forms.CheckBox();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Descripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Fecha_Inicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Fecha_Vencimiento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioDelivery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioMostrador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1.SuspendLayout();
            this.panelInformacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.botonBarraAgregar,
            this.botonBarraEditar,
            this.toolStripSeparator1,
            this.botonBarraBuscar,
            this.txtTextoBusqueda,
            this.toolStripSeparator3});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(862, 25);
            this.toolStrip1.TabIndex = 5;
            this.toolStrip1.TabStop = true;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // botonBarraAgregar
            // 
            this.botonBarraAgregar.Image = global::VenetoDigital.UI.Properties.Resources._90;
            this.botonBarraAgregar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraAgregar.Name = "botonBarraAgregar";
            this.botonBarraAgregar.Size = new System.Drawing.Size(108, 22);
            this.botonBarraAgregar.Text = "Agregar Promo";
            this.botonBarraAgregar.Click += new System.EventHandler(this.botonBarraAgregar_Click);
            // 
            // botonBarraEditar
            // 
            this.botonBarraEditar.Image = global::VenetoDigital.UI.Properties.Resources._47;
            this.botonBarraEditar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.botonBarraEditar.Name = "botonBarraEditar";
            this.botonBarraEditar.Size = new System.Drawing.Size(78, 22);
            this.botonBarraEditar.Text = "Modificar";
            this.botonBarraEditar.Click += new System.EventHandler(this.botonBarraEditar_Click);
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
            // 
            // txtTextoBusqueda
            // 
            this.txtTextoBusqueda.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTextoBusqueda.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTextoBusqueda.Name = "txtTextoBusqueda";
            this.txtTextoBusqueda.Size = new System.Drawing.Size(100, 25);
            this.txtTextoBusqueda.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTextoBusqueda_KeyDown);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // panelInformacion
            // 
            this.panelInformacion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelInformacion.BackColor = System.Drawing.SystemColors.Control;
            this.panelInformacion.Controls.Add(this.dtgListado);
            this.panelInformacion.Location = new System.Drawing.Point(12, 29);
            this.panelInformacion.Name = "panelInformacion";
            this.panelInformacion.Size = new System.Drawing.Size(838, 372);
            this.panelInformacion.TabIndex = 7;
            // 
            // dtgListado
            // 
            this.dtgListado.AllowUserToAddRows = false;
            this.dtgListado.AllowUserToDeleteRows = false;
            this.dtgListado.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtgListado.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgListado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgListado.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dtgListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.Tipo,
            this.Nombre,
            this.Descripcion,
            this.Fecha_Inicio,
            this.Fecha_Vencimiento,
            this.PrecioDelivery,
            this.PrecioMostrador});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgListado.DefaultCellStyle = dataGridViewCellStyle3;
            this.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgListado.Location = new System.Drawing.Point(0, 0);
            this.dtgListado.MultiSelect = false;
            this.dtgListado.Name = "dtgListado";
            this.dtgListado.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgListado.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dtgListado.RowHeadersVisible = false;
            this.dtgListado.RowTemplate.Height = 20;
            this.dtgListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListado.Size = new System.Drawing.Size(838, 372);
            this.dtgListado.TabIndex = 0;
            // 
            // chBoxVigentes
            // 
            this.chBoxVigentes.AutoSize = true;
            this.chBoxVigentes.Location = new System.Drawing.Point(546, 6);
            this.chBoxVigentes.Name = "chBoxVigentes";
            this.chBoxVigentes.Size = new System.Drawing.Size(126, 17);
            this.chBoxVigentes.TabIndex = 0;
            this.chBoxVigentes.Text = "Seleccionar Vigentes";
            this.chBoxVigentes.UseVisualStyleBackColor = true;
            this.chBoxVigentes.CheckedChanged += new System.EventHandler(this.chBoxValidos_CheckedChanged);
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
            // Tipo
            // 
            this.Tipo.DataPropertyName = "Tipo";
            this.Tipo.HeaderText = "Tipo";
            this.Tipo.Name = "Tipo";
            this.Tipo.ReadOnly = true;
            this.Tipo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Tipo.Width = 34;
            // 
            // Nombre
            // 
            this.Nombre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Nombre.DataPropertyName = "Nombre";
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            this.Nombre.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Descripcion
            // 
            this.Descripcion.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Descripcion.DataPropertyName = "Descripcion";
            this.Descripcion.HeaderText = "Descripcion";
            this.Descripcion.Name = "Descripcion";
            this.Descripcion.ReadOnly = true;
            this.Descripcion.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Descripcion.Width = 69;
            // 
            // Fecha_Inicio
            // 
            this.Fecha_Inicio.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Fecha_Inicio.DataPropertyName = "Fecha_Inicio";
            this.Fecha_Inicio.HeaderText = "Fecha_Inicio";
            this.Fecha_Inicio.Name = "Fecha_Inicio";
            this.Fecha_Inicio.ReadOnly = true;
            this.Fecha_Inicio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Fecha_Inicio.Width = 74;
            // 
            // Fecha_Vencimiento
            // 
            this.Fecha_Vencimiento.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Fecha_Vencimiento.DataPropertyName = "Fecha_Vencimiento";
            this.Fecha_Vencimiento.HeaderText = "Fecha_Vencimiento";
            this.Fecha_Vencimiento.Name = "Fecha_Vencimiento";
            this.Fecha_Vencimiento.ReadOnly = true;
            this.Fecha_Vencimiento.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Fecha_Vencimiento.Width = 107;
            // 
            // PrecioDelivery
            // 
            this.PrecioDelivery.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.PrecioDelivery.DataPropertyName = "PrecioDelivery";
            this.PrecioDelivery.HeaderText = "Precio Delivery";
            this.PrecioDelivery.Name = "PrecioDelivery";
            this.PrecioDelivery.ReadOnly = true;
            this.PrecioDelivery.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PrecioDelivery.Width = 84;
            // 
            // PrecioMostrador
            // 
            this.PrecioMostrador.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.PrecioMostrador.DataPropertyName = "PrecioMostrador";
            this.PrecioMostrador.HeaderText = "Precio Mostrador";
            this.PrecioMostrador.Name = "PrecioMostrador";
            this.PrecioMostrador.ReadOnly = true;
            this.PrecioMostrador.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PrecioMostrador.Width = 93;
            // 
            // ABMPromociones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(862, 426);
            this.Controls.Add(this.chBoxVigentes);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.panelInformacion);
            this.Name = "ABMPromociones";
            this.ShowIcon = false;
            this.Text = "Promociones";
            this.Load += new System.EventHandler(this.ABMPromociones_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.panelInformacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        protected System.Windows.Forms.ToolStrip toolStrip1;
        protected System.Windows.Forms.ToolStripButton botonBarraAgregar;
        protected System.Windows.Forms.ToolStripButton botonBarraEditar;
        protected System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton botonBarraBuscar;
        public System.Windows.Forms.ToolStripTextBox txtTextoBusqueda;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        protected System.Windows.Forms.Panel panelInformacion;
        private ControlesVD.GrillaStandard dtgListado;
        private System.Windows.Forms.CheckBox chBoxVigentes;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Descripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn Fecha_Inicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Fecha_Vencimiento;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioDelivery;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioMostrador;
    }
}