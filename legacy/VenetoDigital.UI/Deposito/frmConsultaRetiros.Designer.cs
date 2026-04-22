namespace VenetoDigital.UI.Deposito
{
    partial class frmConsultaRetiros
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
            this.gbBusqueda = new System.Windows.Forms.GroupBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpFechaHasta = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaDesde = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtgListado = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtItemsPedido = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this._Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Fecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Concepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Pedido_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Cliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Direccion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbBusqueda.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbBusqueda
            // 
            this.gbBusqueda.Controls.Add(this.btnBuscar);
            this.gbBusqueda.Controls.Add(this.label3);
            this.gbBusqueda.Controls.Add(this.label2);
            this.gbBusqueda.Controls.Add(this.dtpFechaHasta);
            this.gbBusqueda.Controls.Add(this.dtpFechaDesde);
            this.gbBusqueda.Location = new System.Drawing.Point(12, 12);
            this.gbBusqueda.Name = "gbBusqueda";
            this.gbBusqueda.Size = new System.Drawing.Size(249, 161);
            this.gbBusqueda.TabIndex = 0;
            this.gbBusqueda.TabStop = false;
            this.gbBusqueda.Text = "Buscar:";
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(134, 132);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(109, 23);
            this.btnBuscar.TabIndex = 11;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 52);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Hasta:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Desde:";
            // 
            // dtpFechaHasta
            // 
            this.dtpFechaHasta.CustomFormat = "dd\'/\'MM\'/\'yyyy hh\':\'mm tt";
            this.dtpFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFechaHasta.Location = new System.Drawing.Point(55, 48);
            this.dtpFechaHasta.Name = "dtpFechaHasta";
            this.dtpFechaHasta.Size = new System.Drawing.Size(166, 20);
            this.dtpFechaHasta.TabIndex = 8;
            // 
            // dtpFechaDesde
            // 
            this.dtpFechaDesde.CustomFormat = "dd\'/\'MM\'/\'yyyy hh\':\'mm tt";
            this.dtpFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFechaDesde.Location = new System.Drawing.Point(55, 22);
            this.dtpFechaDesde.Name = "dtpFechaDesde";
            this.dtpFechaDesde.Size = new System.Drawing.Size(166, 20);
            this.dtpFechaDesde.TabIndex = 7;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.dtgListado);
            this.groupBox1.Location = new System.Drawing.Point(13, 179);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(830, 286);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // dtgListado
            // 
            this.dtgListado.AllowUserToAddRows = false;
            this.dtgListado.AllowUserToDeleteRows = false;
            this.dtgListado.AllowUserToResizeRows = false;
            this.dtgListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._Id,
            this._Fecha,
            this._Concepto,
            this._Pedido_Id,
            this._Cliente,
            this._Direccion});
            this.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgListado.Location = new System.Drawing.Point(3, 16);
            this.dtgListado.MultiSelect = false;
            this.dtgListado.Name = "dtgListado";
            this.dtgListado.ReadOnly = true;
            this.dtgListado.RowHeadersVisible = false;
            this.dtgListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListado.Size = new System.Drawing.Size(824, 267);
            this.dtgListado.TabIndex = 0;
            this.dtgListado.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgListado_CellClick);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.txtItemsPedido);
            this.groupBox2.Location = new System.Drawing.Point(267, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(582, 161);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Detalle:";
            // 
            // txtItemsPedido
            // 
            this.txtItemsPedido.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtItemsPedido.BackColor = System.Drawing.Color.White;
            this.txtItemsPedido.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemsPedido.Location = new System.Drawing.Point(6, 19);
            this.txtItemsPedido.Multiline = true;
            this.txtItemsPedido.Name = "txtItemsPedido";
            this.txtItemsPedido.ReadOnly = true;
            this.txtItemsPedido.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtItemsPedido.Size = new System.Drawing.Size(570, 132);
            this.txtItemsPedido.TabIndex = 17;
            this.txtItemsPedido.TabStop = false;
            // 
            // _Id
            // 
            this._Id.DataPropertyName = "_Id";
            this._Id.HeaderText = "Id";
            this._Id.Name = "_Id";
            this._Id.ReadOnly = true;
            this._Id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._Id.Visible = false;
            // 
            // _Fecha
            // 
            this._Fecha.DataPropertyName = "_Fecha";
            this._Fecha.HeaderText = "Fecha";
            this._Fecha.Name = "_Fecha";
            this._Fecha.ReadOnly = true;
            this._Fecha.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // _Concepto
            // 
            this._Concepto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._Concepto.DataPropertyName = "_Concepto";
            this._Concepto.HeaderText = "Concepto";
            this._Concepto.Name = "_Concepto";
            this._Concepto.ReadOnly = true;
            this._Concepto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._Concepto.Width = 59;
            // 
            // _Pedido_Id
            // 
            this._Pedido_Id.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this._Pedido_Id.DataPropertyName = "_Pedido_Id";
            this._Pedido_Id.HeaderText = "N° Pedido";
            this._Pedido_Id.Name = "_Pedido_Id";
            this._Pedido_Id.ReadOnly = true;
            this._Pedido_Id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._Pedido_Id.Width = 61;
            // 
            // _Cliente
            // 
            this._Cliente.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this._Cliente.DataPropertyName = "_Cliente";
            this._Cliente.HeaderText = "Cliente";
            this._Cliente.Name = "_Cliente";
            this._Cliente.ReadOnly = true;
            this._Cliente.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._Cliente.Width = 45;
            // 
            // _Direccion
            // 
            this._Direccion.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._Direccion.DataPropertyName = "_Direccion";
            this._Direccion.HeaderText = "Direccion";
            this._Direccion.Name = "_Direccion";
            this._Direccion.ReadOnly = true;
            this._Direccion.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // frmConsultaRetiros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 477);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbBusqueda);
            this.Name = "frmConsultaRetiros";
            this.ShowIcon = false;
            this.Text = "Consulta de Retiros";
            this.Load += new System.EventHandler(this.frmConsultaRetiros_Load);
            this.gbBusqueda.ResumeLayout(false);
            this.gbBusqueda.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbBusqueda;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dtgListado;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpFechaHasta;
        private System.Windows.Forms.DateTimePicker dtpFechaDesde;
        private System.Windows.Forms.Button btnBuscar;
        private ControlesVD.TextBoxStandard txtItemsPedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Fecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Concepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Pedido_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Cliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Direccion;
    }
}