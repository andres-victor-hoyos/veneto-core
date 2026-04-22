namespace VenetoDigital.UI.Moviles
{
    partial class frmCierreMovil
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCierreMovil));
            this.lblMovil = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtRendicionMovil = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.lblDiferencia = new System.Windows.Forms.Label();
            this.lblEntregasyMovimientos = new System.Windows.Forms.Label();
            this.lblCantidadEntregas = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dtgListado = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.btnCierre = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnVerDetallePedido = new System.Windows.Forms.Button();
            this.Pedido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sistema = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdSistema = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Cliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Telefono = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Domicilio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConceptoMov = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FormaDePago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Importe_Final = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Voucher = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Pago_Online = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioModificado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaPedido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaEntrega = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoraMovimiento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tkt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Vehiculo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMovil
            // 
            this.lblMovil.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMovil.Location = new System.Drawing.Point(12, 9);
            this.lblMovil.Name = "lblMovil";
            this.lblMovil.Size = new System.Drawing.Size(489, 36);
            this.lblMovil.TabIndex = 0;
            this.lblMovil.Text = "Datos movil";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.groupBox1.Controls.Add(this.txtRendicionMovil);
            this.groupBox1.Controls.Add(this.lblDiferencia);
            this.groupBox1.Controls.Add(this.lblEntregasyMovimientos);
            this.groupBox1.Controls.Add(this.lblCantidadEntregas);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(10, 48);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(837, 86);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CAJA";
            // 
            // txtRendicionMovil
            // 
            this.txtRendicionMovil.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRendicionMovil.Location = new System.Drawing.Point(518, 20);
            this.txtRendicionMovil.MaxLength = 7;
            this.txtRendicionMovil.Name = "txtRendicionMovil";
            this.txtRendicionMovil.Size = new System.Drawing.Size(182, 22);
            this.txtRendicionMovil.TabIndex = 11;
            this.txtRendicionMovil.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRendicionMovil.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRendicionMovil_KeyDown);
            // 
            // lblDiferencia
            // 
            this.lblDiferencia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lblDiferencia.ForeColor = System.Drawing.Color.Purple;
            this.lblDiferencia.Location = new System.Drawing.Point(518, 52);
            this.lblDiferencia.Name = "lblDiferencia";
            this.lblDiferencia.Size = new System.Drawing.Size(182, 20);
            this.lblDiferencia.TabIndex = 10;
            this.lblDiferencia.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblEntregasyMovimientos
            // 
            this.lblEntregasyMovimientos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lblEntregasyMovimientos.ForeColor = System.Drawing.Color.Purple;
            this.lblEntregasyMovimientos.Location = new System.Drawing.Point(181, 52);
            this.lblEntregasyMovimientos.Name = "lblEntregasyMovimientos";
            this.lblEntregasyMovimientos.Size = new System.Drawing.Size(182, 20);
            this.lblEntregasyMovimientos.TabIndex = 9;
            this.lblEntregasyMovimientos.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCantidadEntregas
            // 
            this.lblCantidadEntregas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lblCantidadEntregas.ForeColor = System.Drawing.Color.Purple;
            this.lblCantidadEntregas.Location = new System.Drawing.Point(181, 20);
            this.lblCantidadEntregas.Name = "lblCantidadEntregas";
            this.lblCantidadEntregas.Size = new System.Drawing.Size(182, 20);
            this.lblCantidadEntregas.TabIndex = 8;
            this.lblCantidadEntregas.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(396, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 15);
            this.label4.TabIndex = 3;
            this.label4.Text = "Rendición Movil $:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(424, 52);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "Diferencia $:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Entregas y Movimientos $:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(74, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cant. entregas:";
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.dtgListado);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.groupBox2.Location = new System.Drawing.Point(10, 140);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(837, 407);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "DATOS";
            // 
            // dtgListado
            // 
            this.dtgListado.AllowUserToAddRows = false;
            this.dtgListado.AllowUserToDeleteRows = false;
            this.dtgListado.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtgListado.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Pedido,
            this.Sistema,
            this.IdSistema,
            this._Cliente,
            this.Telefono,
            this.Domicilio,
            this.ConceptoMov,
            this.FormaDePago,
            this.Precio,
            this.Importe_Final,
            this.Voucher,
            this.Pago_Online,
            this.PrecioModificado,
            this.FechaPedido,
            this.FechaEntrega,
            this.HoraMovimiento,
            this.tkt,
            this.Vehiculo});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgListado.DefaultCellStyle = dataGridViewCellStyle3;
            this.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgListado.Location = new System.Drawing.Point(3, 17);
            this.dtgListado.MultiSelect = false;
            this.dtgListado.Name = "dtgListado";
            this.dtgListado.ReadOnly = true;
            this.dtgListado.RowHeadersVisible = false;
            this.dtgListado.RowTemplate.Height = 20;
            this.dtgListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListado.Size = new System.Drawing.Size(831, 387);
            this.dtgListado.TabIndex = 0;
            this.dtgListado.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtgListado_KeyDown);
            // 
            // btnCierre
            // 
            this.btnCierre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCierre.Enabled = false;
            this.btnCierre.Location = new System.Drawing.Point(769, 553);
            this.btnCierre.Name = "btnCierre";
            this.btnCierre.Size = new System.Drawing.Size(75, 23);
            this.btnCierre.TabIndex = 7;
            this.btnCierre.Text = "Cierre";
            this.btnCierre.UseVisualStyleBackColor = true;
            this.btnCierre.Click += new System.EventHandler(this.btnCierre_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSalir.Location = new System.Drawing.Point(688, 553);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 6;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnVerDetallePedido
            // 
            this.btnVerDetallePedido.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVerDetallePedido.Location = new System.Drawing.Point(13, 553);
            this.btnVerDetallePedido.Name = "btnVerDetallePedido";
            this.btnVerDetallePedido.Size = new System.Drawing.Size(131, 23);
            this.btnVerDetallePedido.TabIndex = 5;
            this.btnVerDetallePedido.Text = "Detalle ( F3 )";
            this.btnVerDetallePedido.UseVisualStyleBackColor = true;
            this.btnVerDetallePedido.Click += new System.EventHandler(this.btnVerDetallePedido_Click);
            // 
            // Pedido
            // 
            this.Pedido.DataPropertyName = "Pedido";
            this.Pedido.HeaderText = "Pedido";
            this.Pedido.Name = "Pedido";
            this.Pedido.ReadOnly = true;
            this.Pedido.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Pedido.Visible = false;
            this.Pedido.Width = 50;
            // 
            // Sistema
            // 
            this.Sistema.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Sistema.DataPropertyName = "Sistema";
            this.Sistema.HeaderText = "";
            this.Sistema.MinimumWidth = 15;
            this.Sistema.Name = "Sistema";
            this.Sistema.ReadOnly = true;
            this.Sistema.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Sistema.Width = 15;
            // 
            // IdSistema
            // 
            this.IdSistema.DataPropertyName = "IdSistema";
            this.IdSistema.HeaderText = "IdSistema";
            this.IdSistema.Name = "IdSistema";
            this.IdSistema.ReadOnly = true;
            this.IdSistema.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IdSistema.Visible = false;
            // 
            // _Cliente
            // 
            this._Cliente.DataPropertyName = "_Cliente";
            this._Cliente.HeaderText = "Cliente";
            this._Cliente.Name = "_Cliente";
            this._Cliente.ReadOnly = true;
            this._Cliente.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._Cliente.Width = 68;
            // 
            // Telefono
            // 
            this.Telefono.DataPropertyName = "Telefono";
            this.Telefono.HeaderText = "Telefono";
            this.Telefono.Name = "Telefono";
            this.Telefono.ReadOnly = true;
            this.Telefono.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Telefono.Width = 78;
            // 
            // Domicilio
            // 
            this.Domicilio.DataPropertyName = "Domicilio";
            this.Domicilio.HeaderText = "Domicilio";
            this.Domicilio.Name = "Domicilio";
            this.Domicilio.ReadOnly = true;
            this.Domicilio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Domicilio.Width = 82;
            // 
            // ConceptoMov
            // 
            this.ConceptoMov.DataPropertyName = "Concepto";
            this.ConceptoMov.HeaderText = "Concepto";
            this.ConceptoMov.Name = "ConceptoMov";
            this.ConceptoMov.ReadOnly = true;
            this.ConceptoMov.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ConceptoMov.Width = 82;
            // 
            // FormaDePago
            // 
            this.FormaDePago.DataPropertyName = "FormaDePago";
            this.FormaDePago.HeaderText = "Forma de Pago";
            this.FormaDePago.Name = "FormaDePago";
            this.FormaDePago.ReadOnly = true;
            this.FormaDePago.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.FormaDePago.ToolTipText = "Forma de pago";
            this.FormaDePago.Width = 79;
            // 
            // Precio
            // 
            this.Precio.DataPropertyName = "Precio";
            this.Precio.HeaderText = "Precio";
            this.Precio.Name = "Precio";
            this.Precio.ReadOnly = true;
            this.Precio.Width = 72;
            // 
            // Importe_Final
            // 
            this.Importe_Final.DataPropertyName = "Importe_Final";
            this.Importe_Final.HeaderText = "Importe Final";
            this.Importe_Final.Name = "Importe_Final";
            this.Importe_Final.ReadOnly = true;
            this.Importe_Final.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Importe_Final.Width = 72;
            // 
            // Voucher
            // 
            this.Voucher.DataPropertyName = "Voucher";
            this.Voucher.HeaderText = "Voucher";
            this.Voucher.Name = "Voucher";
            this.Voucher.ReadOnly = true;
            this.Voucher.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Voucher.Width = 70;
            // 
            // Pago_Online
            // 
            this.Pago_Online.DataPropertyName = "Pago_Online";
            this.Pago_Online.HeaderText = "Pago_Online";
            this.Pago_Online.Name = "Pago_Online";
            this.Pago_Online.ReadOnly = true;
            this.Pago_Online.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Pago_Online.Width = 72;
            // 
            // PrecioModificado
            // 
            this.PrecioModificado.DataPropertyName = "PrecioModificado";
            this.PrecioModificado.HeaderText = "Precio Modif.";
            this.PrecioModificado.Name = "PrecioModificado";
            this.PrecioModificado.ReadOnly = true;
            this.PrecioModificado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PrecioModificado.Width = 94;
            // 
            // FechaPedido
            // 
            this.FechaPedido.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.FechaPedido.DataPropertyName = "FechaPedido";
            this.FechaPedido.HeaderText = "Fecha Pedido";
            this.FechaPedido.Name = "FechaPedido";
            this.FechaPedido.ReadOnly = true;
            this.FechaPedido.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.FechaPedido.Width = 80;
            // 
            // FechaEntrega
            // 
            this.FechaEntrega.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.FechaEntrega.DataPropertyName = "FechaEntrega";
            this.FechaEntrega.HeaderText = "Fecha de Entrega";
            this.FechaEntrega.Name = "FechaEntrega";
            this.FechaEntrega.ReadOnly = true;
            this.FechaEntrega.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.FechaEntrega.Width = 99;
            // 
            // HoraMovimiento
            // 
            this.HoraMovimiento.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.HoraMovimiento.DataPropertyName = "HoraMovimiento";
            this.HoraMovimiento.HeaderText = "Fecha Movimiento";
            this.HoraMovimiento.Name = "HoraMovimiento";
            this.HoraMovimiento.ReadOnly = true;
            this.HoraMovimiento.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.HoraMovimiento.Width = 103;
            // 
            // tkt
            // 
            this.tkt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.tkt.DataPropertyName = "tkt";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Red;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Red;
            this.tkt.DefaultCellStyle = dataGridViewCellStyle2;
            this.tkt.HeaderText = "tkt";
            this.tkt.Name = "tkt";
            this.tkt.ReadOnly = true;
            this.tkt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tkt.Width = 25;
            // 
            // Vehiculo
            // 
            this.Vehiculo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Vehiculo.DataPropertyName = "Vehiculo";
            this.Vehiculo.HeaderText = "Vehiculo";
            this.Vehiculo.Name = "Vehiculo";
            this.Vehiculo.ReadOnly = true;
            this.Vehiculo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Vehiculo.Width = 60;
            // 
            // frmCierreMovil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(859, 592);
            this.Controls.Add(this.btnVerDetallePedido);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnCierre);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblMovil);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(869, 621);
            this.Name = "frmCierreMovil";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cierre";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmCierreMovil_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCierreMovil_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblMovil;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private ControlesVD.GrillaStandard dtgListado;
        private System.Windows.Forms.Button btnCierre;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDiferencia;
        private System.Windows.Forms.Label lblEntregasyMovimientos;
        private System.Windows.Forms.Label lblCantidadEntregas;
        private ControlesVD.TextBoxStandardDecimals txtRendicionMovil;
        private System.Windows.Forms.Button btnVerDetallePedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn Pedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sistema;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdSistema;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Cliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn Telefono;
        private System.Windows.Forms.DataGridViewTextBoxColumn Domicilio;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConceptoMov;
        private System.Windows.Forms.DataGridViewTextBoxColumn FormaDePago;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Importe_Final;
        private System.Windows.Forms.DataGridViewTextBoxColumn Voucher;
        private System.Windows.Forms.DataGridViewTextBoxColumn Pago_Online;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioModificado;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaPedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaEntrega;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoraMovimiento;
        private System.Windows.Forms.DataGridViewTextBoxColumn tkt;
        private System.Windows.Forms.DataGridViewTextBoxColumn Vehiculo;
    }
}