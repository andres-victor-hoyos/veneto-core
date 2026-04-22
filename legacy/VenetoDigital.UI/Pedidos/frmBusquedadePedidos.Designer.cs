namespace VenetoDigital.UI.Pedidos
{
    partial class frmBusquedadePedidos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBusquedadePedidos));
            this.gbBusqueda = new System.Windows.Forms.GroupBox();
            this.lblContador = new System.Windows.Forms.Label();
            this.cbListSistema = new System.Windows.Forms.CheckedListBox();
            this.cmbMoviles = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTelefono = new VenetoDigital.UI.ControlesVD.TextBoxStandardOnlyNumbers();
            this.label6 = new System.Windows.Forms.Label();
            this.txtDomicilioCalle = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtApellido = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.label4 = new System.Windows.Forms.Label();
            this.cbPlanillasActivas = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpFechaHasta = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaDesde = new System.Windows.Forms.DateTimePicker();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbEstados = new System.Windows.Forms.ComboBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dtgListado = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.txtItemsPedido = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.menu = new System.Windows.Forms.ToolStrip();
            this.btnDesmarcar = new System.Windows.Forms.ToolStripButton();
            this.btnCobrar = new System.Windows.Forms.ToolStripButton();
            this.gbBusqueda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.menu.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbBusqueda
            // 
            this.gbBusqueda.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbBusqueda.Controls.Add(this.lblContador);
            this.gbBusqueda.Controls.Add(this.cbListSistema);
            this.gbBusqueda.Controls.Add(this.cmbMoviles);
            this.gbBusqueda.Controls.Add(this.label7);
            this.gbBusqueda.Controls.Add(this.txtTelefono);
            this.gbBusqueda.Controls.Add(this.label6);
            this.gbBusqueda.Controls.Add(this.txtDomicilioCalle);
            this.gbBusqueda.Controls.Add(this.label5);
            this.gbBusqueda.Controls.Add(this.txtApellido);
            this.gbBusqueda.Controls.Add(this.label4);
            this.gbBusqueda.Controls.Add(this.cbPlanillasActivas);
            this.gbBusqueda.Controls.Add(this.label3);
            this.gbBusqueda.Controls.Add(this.label2);
            this.gbBusqueda.Controls.Add(this.dtpFechaHasta);
            this.gbBusqueda.Controls.Add(this.dtpFechaDesde);
            this.gbBusqueda.Controls.Add(this.btnBuscar);
            this.gbBusqueda.Controls.Add(this.label1);
            this.gbBusqueda.Controls.Add(this.cmbEstados);
            this.gbBusqueda.Location = new System.Drawing.Point(12, 29);
            this.gbBusqueda.Name = "gbBusqueda";
            this.gbBusqueda.Size = new System.Drawing.Size(964, 151);
            this.gbBusqueda.TabIndex = 5;
            this.gbBusqueda.TabStop = false;
            this.gbBusqueda.Text = "Buscar";
            // 
            // lblContador
            // 
            this.lblContador.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblContador.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContador.Location = new System.Drawing.Point(802, 124);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(153, 18);
            this.lblContador.TabIndex = 70;
            this.lblContador.Text = " 0 Pedidos";
            this.lblContador.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // cbListSistema
            // 
            this.cbListSistema.CheckOnClick = true;
            this.cbListSistema.FormattingEnabled = true;
            this.cbListSistema.HorizontalScrollbar = true;
            this.cbListSistema.Location = new System.Drawing.Point(416, 74);
            this.cbListSistema.Name = "cbListSistema";
            this.cbListSistema.Size = new System.Drawing.Size(315, 64);
            this.cbListSistema.TabIndex = 68;
            // 
            // cmbMoviles
            // 
            this.cmbMoviles.AccessibleDescription = "";
            this.cmbMoviles.DisplayMember = "NumeroString";
            this.cmbMoviles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMoviles.FormattingEnabled = true;
            this.cmbMoviles.Location = new System.Drawing.Point(462, 47);
            this.cmbMoviles.Name = "cmbMoviles";
            this.cmbMoviles.Size = new System.Drawing.Size(269, 21);
            this.cmbMoviles.TabIndex = 15;
            this.cmbMoviles.ValueMember = "Id";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(421, 51);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(35, 13);
            this.label7.TabIndex = 14;
            this.label7.Text = "Movil:";
            // 
            // txtTelefono
            // 
            this.txtTelefono.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTelefono.Location = new System.Drawing.Point(54, 120);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(153, 20);
            this.txtTelefono.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(2, 124);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Telefono: ";
            // 
            // txtDomicilioCalle
            // 
            this.txtDomicilioCalle.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDomicilioCalle.Location = new System.Drawing.Point(279, 94);
            this.txtDomicilioCalle.Name = "txtDomicilioCalle";
            this.txtDomicilioCalle.Size = new System.Drawing.Size(116, 20);
            this.txtDomicilioCalle.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(227, 98);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "Domicilio: ";
            // 
            // txtApellido
            // 
            this.txtApellido.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtApellido.Location = new System.Drawing.Point(54, 94);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(153, 20);
            this.txtApellido.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 98);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Apellido: ";
            // 
            // cbPlanillasActivas
            // 
            this.cbPlanillasActivas.AutoSize = true;
            this.cbPlanillasActivas.Checked = true;
            this.cbPlanillasActivas.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbPlanillasActivas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPlanillasActivas.Location = new System.Drawing.Point(53, 51);
            this.cbPlanillasActivas.Name = "cbPlanillasActivas";
            this.cbPlanillasActivas.Size = new System.Drawing.Size(287, 20);
            this.cbPlanillasActivas.TabIndex = 7;
            this.cbPlanillasActivas.Text = "Mostrar pedidos de Planillas Abiertas";
            this.cbPlanillasActivas.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(205, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Hasta:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Desde:";
            // 
            // dtpFechaHasta
            // 
            this.dtpFechaHasta.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFechaHasta.Location = new System.Drawing.Point(244, 18);
            this.dtpFechaHasta.Name = "dtpFechaHasta";
            this.dtpFechaHasta.Size = new System.Drawing.Size(151, 20);
            this.dtpFechaHasta.TabIndex = 4;
            // 
            // dtpFechaDesde
            // 
            this.dtpFechaDesde.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFechaDesde.Location = new System.Drawing.Point(53, 18);
            this.dtpFechaDesde.Name = "dtpFechaDesde";
            this.dtpFechaDesde.Size = new System.Drawing.Size(146, 20);
            this.dtpFechaDesde.TabIndex = 3;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscar.Image = global::VenetoDigital.UI.Properties.Resources.BUSCAR;
            this.btnBuscar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBuscar.Location = new System.Drawing.Point(856, 22);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(74, 62);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(413, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Estado:";
            // 
            // cmbEstados
            // 
            this.cmbEstados.DisplayMember = "Descripcion";
            this.cmbEstados.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstados.FormattingEnabled = true;
            this.cmbEstados.Location = new System.Drawing.Point(462, 19);
            this.cmbEstados.Name = "cmbEstados";
            this.cmbEstados.Size = new System.Drawing.Size(269, 21);
            this.cmbEstados.TabIndex = 0;
            this.cmbEstados.ValueMember = "Id";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(12, 186);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dtgListado);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.txtItemsPedido);
            this.splitContainer1.Size = new System.Drawing.Size(964, 295);
            this.splitContainer1.SplitterDistance = 225;
            this.splitContainer1.SplitterWidth = 10;
            this.splitContainer1.TabIndex = 6;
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
            this.dtgListado.Size = new System.Drawing.Size(964, 225);
            this.dtgListado.TabIndex = 0;
            this.dtgListado.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgListado_CellClick);
            this.dtgListado.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgListado_RowEnter);
            this.dtgListado.SelectionChanged += new System.EventHandler(this.dtgListado_SelectionChanged);
            // 
            // txtItemsPedido
            // 
            this.txtItemsPedido.BackColor = System.Drawing.Color.White;
            this.txtItemsPedido.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemsPedido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtItemsPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemsPedido.Location = new System.Drawing.Point(0, 0);
            this.txtItemsPedido.Multiline = true;
            this.txtItemsPedido.Name = "txtItemsPedido";
            this.txtItemsPedido.ReadOnly = true;
            this.txtItemsPedido.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtItemsPedido.Size = new System.Drawing.Size(964, 60);
            this.txtItemsPedido.TabIndex = 18;
            this.txtItemsPedido.TabStop = false;
            // 
            // menu
            // 
            this.menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnDesmarcar,
            this.btnCobrar});
            this.menu.Location = new System.Drawing.Point(0, 0);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(996, 25);
            this.menu.TabIndex = 7;
            this.menu.Text = "toolStrip1";
            // 
            // btnDesmarcar
            // 
            this.btnDesmarcar.Image = global::VenetoDigital.UI.Properties.Resources.aceptar;
            this.btnDesmarcar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnDesmarcar.Name = "btnDesmarcar";
            this.btnDesmarcar.Size = new System.Drawing.Size(84, 22);
            this.btnDesmarcar.Text = "Desmascar";
            this.btnDesmarcar.Click += new System.EventHandler(this.btnDesmarcar_Click);
            // 
            // btnCobrar
            // 
            this.btnCobrar.Image = global::VenetoDigital.UI.Iconos.precios;
            this.btnCobrar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnCobrar.Name = "btnCobrar";
            this.btnCobrar.Size = new System.Drawing.Size(100, 22);
            this.btnCobrar.Text = "Cobrar Deuda";
            this.btnCobrar.Click += new System.EventHandler(this.btnCobrar_Click);
            // 
            // frmBusquedadePedidos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(996, 505);
            this.Controls.Add(this.menu);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.gbBusqueda);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1012, 532);
            this.Name = "frmBusquedadePedidos";
            this.Text = "Pedidos Entregados";
            this.Load += new System.EventHandler(this.frmPedidosaCobrar_Load);
            this.gbBusqueda.ResumeLayout(false);
            this.gbBusqueda.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ControlesVD.GrillaStandard dtgListado;
        private System.Windows.Forms.GroupBox gbBusqueda;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbEstados;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpFechaHasta;
        private System.Windows.Forms.DateTimePicker dtpFechaDesde;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private ControlesVD.TextBoxStandard txtItemsPedido;
        private System.Windows.Forms.ToolStrip menu;
        private System.Windows.Forms.ToolStripButton btnDesmarcar;
        private System.Windows.Forms.ToolStripButton btnCobrar;
        private System.Windows.Forms.CheckBox cbPlanillasActivas;
        private ControlesVD.TextBoxStandard txtApellido;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDomicilioCalle;
        private System.Windows.Forms.Label label5;
        private ControlesVD.TextBoxStandardOnlyNumbers txtTelefono;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbMoviles;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckedListBox cbListSistema;
        private System.Windows.Forms.Label lblContador;
    }
}