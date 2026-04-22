namespace VenetoDigital.UI.Pedidos
{
    partial class frmPedidosProgramados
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPedidosProgramados));
            this.dtgPedidos = new System.Windows.Forms.DataGridView();
            this.backgroundWorkerPedidos = new System.ComponentModel.BackgroundWorker();
            this.bWorkerActualizarStock = new System.ComponentModel.BackgroundWorker();
            this.toolStripClientes = new System.Windows.Forms.ToolStrip();
            this.toolBtnPreparar = new System.Windows.Forms.ToolStripButton();
            this.btnImprimirComanda = new System.Windows.Forms.ToolStripButton();
            this.btnDesmarcar = new System.Windows.Forms.ToolStripButton();
            this.statusTolBar = new System.Windows.Forms.StatusStrip();
            this.lblF3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblImprimirComandaF5 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblCancelar = new System.Windows.Forms.ToolStripStatusLabel();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TelefonoCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClienteCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Domicilio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaCargaPedido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaAvisoPedido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaProgramada = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FormadePago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PedidoPreparado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Impreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dtgPedidos)).BeginInit();
            this.toolStripClientes.SuspendLayout();
            this.statusTolBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtgPedidos
            // 
            this.dtgPedidos.AllowUserToAddRows = false;
            this.dtgPedidos.AllowUserToDeleteRows = false;
            this.dtgPedidos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.dtgPedidos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgPedidos.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgPedidos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dtgPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgPedidos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.TelefonoCol,
            this.IdCliente,
            this.ClienteCol,
            this.Domicilio,
            this.FechaCargaPedido,
            this.FechaAvisoPedido,
            this.FechaProgramada,
            this.Precio,
            this.FormadePago,
            this.PedidoPreparado,
            this.Impreso});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgPedidos.DefaultCellStyle = dataGridViewCellStyle4;
            this.dtgPedidos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgPedidos.Location = new System.Drawing.Point(0, 25);
            this.dtgPedidos.MultiSelect = false;
            this.dtgPedidos.Name = "dtgPedidos";
            this.dtgPedidos.ReadOnly = true;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgPedidos.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dtgPedidos.RowHeadersVisible = false;
            this.dtgPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgPedidos.Size = new System.Drawing.Size(1041, 386);
            this.dtgPedidos.StandardTab = true;
            this.dtgPedidos.TabIndex = 5;
            this.dtgPedidos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgPedidos_CellClick);
            this.dtgPedidos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgPedidos_CellDoubleClick);
            this.dtgPedidos.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgPedidos_RowEnter);
            this.dtgPedidos.RowLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgPedidos_RowLeave);
            this.dtgPedidos.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtgPedidos_KeyDown);
            // 
            // toolStripClientes
            // 
            this.toolStripClientes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolBtnPreparar,
            this.btnImprimirComanda,
            this.btnDesmarcar});
            this.toolStripClientes.Location = new System.Drawing.Point(0, 0);
            this.toolStripClientes.Name = "toolStripClientes";
            this.toolStripClientes.Size = new System.Drawing.Size(1041, 25);
            this.toolStripClientes.TabIndex = 59;
            this.toolStripClientes.Text = "toolStrip1";
            // 
            // toolBtnPreparar
            // 
            this.toolBtnPreparar.Image = global::VenetoDigital.UI.IconosSmall.preparar;
            this.toolBtnPreparar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtnPreparar.Name = "toolBtnPreparar";
            this.toolBtnPreparar.Size = new System.Drawing.Size(71, 22);
            this.toolBtnPreparar.Text = "Preparar";
            this.toolBtnPreparar.Click += new System.EventHandler(this.toolBtnPreparar_Click);
            // 
            // btnImprimirComanda
            // 
            this.btnImprimirComanda.Image = global::VenetoDigital.UI.IconosSmall.comanda;
            this.btnImprimirComanda.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnImprimirComanda.Name = "btnImprimirComanda";
            this.btnImprimirComanda.Size = new System.Drawing.Size(128, 22);
            this.btnImprimirComanda.Text = "Imprimir Comanda";
            this.btnImprimirComanda.Click += new System.EventHandler(this.btnImprimirComanda_Click);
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
            // statusTolBar
            // 
            this.statusTolBar.BackColor = System.Drawing.SystemColors.Control;
            this.statusTolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblF3,
            this.lblImprimirComandaF5,
            this.lblCancelar});
            this.statusTolBar.Location = new System.Drawing.Point(0, 389);
            this.statusTolBar.Name = "statusTolBar";
            this.statusTolBar.Size = new System.Drawing.Size(1041, 22);
            this.statusTolBar.TabIndex = 60;
            this.statusTolBar.Text = "statusStrip1";
            // 
            // lblF3
            // 
            this.lblF3.Name = "lblF3";
            this.lblF3.Size = new System.Drawing.Size(129, 17);
            this.lblF3.Text = "[ F3-Modificar Pedido ]";
            // 
            // lblImprimirComandaF5
            // 
            this.lblImprimirComandaF5.Name = "lblImprimirComandaF5";
            this.lblImprimirComandaF5.Size = new System.Drawing.Size(142, 17);
            this.lblImprimirComandaF5.Text = "[F5 - Imprimir Comanda ]";
            // 
            // lblCancelar
            // 
            this.lblCancelar.Name = "lblCancelar";
            this.lblCancelar.Size = new System.Drawing.Size(136, 17);
            this.lblCancelar.Text = "[ Supr-Cancelar Pedido ]";
            // 
            // Id
            // 
            this.Id.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "N°";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Id.Visible = false;
            this.Id.Width = 25;
            // 
            // TelefonoCol
            // 
            this.TelefonoCol.DataPropertyName = "TelefonoCol";
            this.TelefonoCol.HeaderText = "Telefono";
            this.TelefonoCol.Name = "TelefonoCol";
            this.TelefonoCol.ReadOnly = true;
            this.TelefonoCol.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // IdCliente
            // 
            this.IdCliente.DataPropertyName = "IdCliente";
            this.IdCliente.HeaderText = "IdCliente";
            this.IdCliente.Name = "IdCliente";
            this.IdCliente.ReadOnly = true;
            this.IdCliente.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IdCliente.Visible = false;
            // 
            // ClienteCol
            // 
            this.ClienteCol.DataPropertyName = "ClienteCol";
            this.ClienteCol.HeaderText = "Cliente";
            this.ClienteCol.Name = "ClienteCol";
            this.ClienteCol.ReadOnly = true;
            this.ClienteCol.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ClienteCol.Width = 69;
            // 
            // Domicilio
            // 
            this.Domicilio.DataPropertyName = "Domicilio";
            this.Domicilio.HeaderText = "Domicilio";
            this.Domicilio.Name = "Domicilio";
            this.Domicilio.ReadOnly = true;
            this.Domicilio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Domicilio.Width = 239;
            // 
            // FechaCargaPedido
            // 
            this.FechaCargaPedido.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.FechaCargaPedido.DataPropertyName = "FechaCargaPedido";
            this.FechaCargaPedido.HeaderText = "Fecha";
            this.FechaCargaPedido.Name = "FechaCargaPedido";
            this.FechaCargaPedido.ReadOnly = true;
            this.FechaCargaPedido.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.FechaCargaPedido.Width = 43;
            // 
            // FechaAvisoPedido
            // 
            this.FechaAvisoPedido.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.FechaAvisoPedido.DataPropertyName = "FechaAvisoPedido";
            this.FechaAvisoPedido.HeaderText = "Fecha Aviso";
            this.FechaAvisoPedido.Name = "FechaAvisoPedido";
            this.FechaAvisoPedido.ReadOnly = true;
            this.FechaAvisoPedido.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.FechaAvisoPedido.Width = 72;
            // 
            // FechaProgramada
            // 
            this.FechaProgramada.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.FechaProgramada.DataPropertyName = "FechaProgramada";
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FechaProgramada.DefaultCellStyle = dataGridViewCellStyle3;
            this.FechaProgramada.HeaderText = "Fecha Programada ";
            this.FechaProgramada.Name = "FechaProgramada";
            this.FechaProgramada.ReadOnly = true;
            this.FechaProgramada.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.FechaProgramada.Width = 96;
            // 
            // Precio
            // 
            this.Precio.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Precio.DataPropertyName = "Precio";
            this.Precio.HeaderText = "Precio";
            this.Precio.Name = "Precio";
            this.Precio.ReadOnly = true;
            this.Precio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // FormadePago
            // 
            this.FormadePago.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.FormadePago.DataPropertyName = "FormadePago";
            this.FormadePago.HeaderText = "FormadePago";
            this.FormadePago.Name = "FormadePago";
            this.FormadePago.ReadOnly = true;
            this.FormadePago.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.FormadePago.Width = 79;
            // 
            // PedidoPreparado
            // 
            this.PedidoPreparado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.PedidoPreparado.DataPropertyName = "FechaArmado";
            this.PedidoPreparado.HeaderText = "Preparado";
            this.PedidoPreparado.Name = "PedidoPreparado";
            this.PedidoPreparado.ReadOnly = true;
            this.PedidoPreparado.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.PedidoPreparado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PedidoPreparado.Width = 62;
            // 
            // Impreso
            // 
            this.Impreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Impreso.DataPropertyName = "FechaImpresionProgramada";
            this.Impreso.HeaderText = "Impreso";
            this.Impreso.Name = "Impreso";
            this.Impreso.ReadOnly = true;
            this.Impreso.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Impreso.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Impreso.Width = 50;
            // 
            // frmPedidosProgramados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1041, 411);
            this.Controls.Add(this.statusTolBar);
            this.Controls.Add(this.dtgPedidos);
            this.Controls.Add(this.toolStripClientes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.Name = "frmPedidosProgramados";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pedidos Programados";
            this.Load += new System.EventHandler(this.frmPedidosProgramados_Load);
            this.Shown += new System.EventHandler(this.frmPedidosProgramados_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPedidosProgramados_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dtgPedidos)).EndInit();
            this.toolStripClientes.ResumeLayout(false);
            this.toolStripClientes.PerformLayout();
            this.statusTolBar.ResumeLayout(false);
            this.statusTolBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgPedidos;
        private System.ComponentModel.BackgroundWorker backgroundWorkerPedidos;
        private System.ComponentModel.BackgroundWorker bWorkerActualizarStock;
        private System.Windows.Forms.ToolStrip toolStripClientes;
        private System.Windows.Forms.ToolStripButton toolBtnPreparar;
        private System.Windows.Forms.StatusStrip statusTolBar;
        private System.Windows.Forms.ToolStripStatusLabel lblF3;
        private System.Windows.Forms.ToolStripStatusLabel lblCancelar;
        private System.Windows.Forms.ToolStripButton btnImprimirComanda;
        private System.Windows.Forms.ToolStripStatusLabel lblImprimirComandaF5;
        private System.Windows.Forms.ToolStripButton btnDesmarcar;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn TelefonoCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClienteCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn Domicilio;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaCargaPedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaAvisoPedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaProgramada;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn FormadePago;
        private System.Windows.Forms.DataGridViewTextBoxColumn PedidoPreparado;
        private System.Windows.Forms.DataGridViewTextBoxColumn Impreso;
    }
}