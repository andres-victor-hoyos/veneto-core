namespace VenetoDigital.UI
{
    partial class frmAsignarPedidosMovil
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.BottomToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.TopToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.RightToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.LeftToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.ContentPanel = new System.Windows.Forms.ToolStripContentPanel();
            this.toolStripAsignar = new System.Windows.Forms.ToolStrip();
            this.btnIntervalo = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonRefrescar = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButtonAsignar = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonCancelar = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnDesmarcar = new System.Windows.Forms.ToolStripButton();
            this.tslSeparador = new System.Windows.Forms.ToolStripLabel();
            this.toolBtnMapa = new System.Windows.Forms.ToolStripButton();
            this.lblCancelarPedido = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolBtVerDetalle = new System.Windows.Forms.ToolStripButton();
            this.toolBtnPantallaCompletaClose = new System.Windows.Forms.ToolStripButton();
            this.toolBtnPantallaCompleta = new System.Windows.Forms.ToolStripButton();
            this.status = new System.Windows.Forms.StatusStrip();
            this.spcPedidos = new System.Windows.Forms.SplitContainer();
            this.txtNumeroMovil = new VenetoDigital.UI.ControlesVD.TextBoxStandardOnlyNumbers();
            this.dtgListado = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdSistema = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sistema = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdMovil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Telefono = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Domicilio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FormadePago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ImporteFinal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Demora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Precio_Modificado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Movil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Estado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tkt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtItemsPedido = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.bWorkerActualizarStock = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorkerPedidos = new System.ComponentModel.BackgroundWorker();
            this.toolStripAsignar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcPedidos)).BeginInit();
            this.spcPedidos.Panel1.SuspendLayout();
            this.spcPedidos.Panel2.SuspendLayout();
            this.spcPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.SuspendLayout();
            // 
            // BottomToolStripPanel
            // 
            this.BottomToolStripPanel.Location = new System.Drawing.Point(0, 0);
            this.BottomToolStripPanel.Name = "BottomToolStripPanel";
            this.BottomToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.BottomToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.BottomToolStripPanel.Size = new System.Drawing.Size(0, 0);
            // 
            // TopToolStripPanel
            // 
            this.TopToolStripPanel.Location = new System.Drawing.Point(0, 0);
            this.TopToolStripPanel.Name = "TopToolStripPanel";
            this.TopToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.TopToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.TopToolStripPanel.Size = new System.Drawing.Size(0, 0);
            // 
            // RightToolStripPanel
            // 
            this.RightToolStripPanel.Location = new System.Drawing.Point(0, 0);
            this.RightToolStripPanel.Name = "RightToolStripPanel";
            this.RightToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.RightToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.RightToolStripPanel.Size = new System.Drawing.Size(0, 0);
            // 
            // LeftToolStripPanel
            // 
            this.LeftToolStripPanel.Location = new System.Drawing.Point(0, 0);
            this.LeftToolStripPanel.Name = "LeftToolStripPanel";
            this.LeftToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.LeftToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.LeftToolStripPanel.Size = new System.Drawing.Size(0, 0);
            // 
            // ContentPanel
            // 
            this.ContentPanel.AutoScroll = true;
            this.ContentPanel.Size = new System.Drawing.Size(822, 476);
            // 
            // toolStripAsignar
            // 
            this.toolStripAsignar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnIntervalo,
            this.toolStripButtonRefrescar,
            this.toolStripSeparator3,
            this.toolStripButtonAsignar,
            this.toolStripButtonCancelar,
            this.toolStripSeparator1,
            this.btnDesmarcar,
            this.tslSeparador,
            this.toolBtnMapa,
            this.lblCancelarPedido,
            this.toolStripSeparator4,
            this.toolBtVerDetalle,
            this.toolBtnPantallaCompletaClose,
            this.toolBtnPantallaCompleta});
            this.toolStripAsignar.Location = new System.Drawing.Point(0, 0);
            this.toolStripAsignar.Name = "toolStripAsignar";
            this.toolStripAsignar.Size = new System.Drawing.Size(931, 25);
            this.toolStripAsignar.TabIndex = 0;
            this.toolStripAsignar.Text = "toolStrip1";
            // 
            // btnIntervalo
            // 
            this.btnIntervalo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnIntervalo.Image = global::VenetoDigital.UI.Properties.Resources.wi0122_32;
            this.btnIntervalo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnIntervalo.Name = "btnIntervalo";
            this.btnIntervalo.Size = new System.Drawing.Size(23, 22);
            this.btnIntervalo.Text = "refresco automático";
            this.btnIntervalo.Click += new System.EventHandler(this.btnIntervalo_Click);
            // 
            // toolStripButtonRefrescar
            // 
            this.toolStripButtonRefrescar.Image = global::VenetoDigital.UI.Properties.Resources.refresh;
            this.toolStripButtonRefrescar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonRefrescar.Name = "toolStripButtonRefrescar";
            this.toolStripButtonRefrescar.Size = new System.Drawing.Size(75, 22);
            this.toolStripButtonRefrescar.Text = "Refrescar";
            this.toolStripButtonRefrescar.Click += new System.EventHandler(this.toolStripButtonRefrescar_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButtonAsignar
            // 
            this.toolStripButtonAsignar.Image = global::VenetoDigital.UI.Properties.Resources._47;
            this.toolStripButtonAsignar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonAsignar.Name = "toolStripButtonAsignar";
            this.toolStripButtonAsignar.Size = new System.Drawing.Size(67, 22);
            this.toolStripButtonAsignar.Text = "Asignar";
            this.toolStripButtonAsignar.Click += new System.EventHandler(this.toolStripButtonAsignar_Click);
            // 
            // toolStripButtonCancelar
            // 
            this.toolStripButtonCancelar.Image = global::VenetoDigital.UI.Properties.Resources._258;
            this.toolStripButtonCancelar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonCancelar.Name = "toolStripButtonCancelar";
            this.toolStripButtonCancelar.Size = new System.Drawing.Size(117, 22);
            this.toolStripButtonCancelar.Text = "Desasignar Movil";
            this.toolStripButtonCancelar.Click += new System.EventHandler(this.toolStripButtonCancelar_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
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
            // tslSeparador
            // 
            this.tslSeparador.Name = "tslSeparador";
            this.tslSeparador.Size = new System.Drawing.Size(64, 22);
            this.tslSeparador.Text = "                   ";
            // 
            // toolBtnMapa
            // 
            this.toolBtnMapa.Image = global::VenetoDigital.UI.Iconos.GMapa2;
            this.toolBtnMapa.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtnMapa.Name = "toolBtnMapa";
            this.toolBtnMapa.Size = new System.Drawing.Size(57, 22);
            this.toolBtnMapa.Text = "Mapa";
            this.toolBtnMapa.Click += new System.EventHandler(this.toolBtnMapa_Click);
            // 
            // lblCancelarPedido
            // 
            this.lblCancelarPedido.Image = global::VenetoDigital.UI.Properties.Resources.salir;
            this.lblCancelarPedido.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.lblCancelarPedido.Name = "lblCancelarPedido";
            this.lblCancelarPedido.Size = new System.Drawing.Size(113, 22);
            this.lblCancelarPedido.Text = "Cancelar Pedido";
            this.lblCancelarPedido.Click += new System.EventHandler(this.lblCancelarPedido_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // toolBtVerDetalle
            // 
            this.toolBtVerDetalle.Image = global::VenetoDigital.UI.Iconos.info_20;
            this.toolBtVerDetalle.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtVerDetalle.Name = "toolBtVerDetalle";
            this.toolBtVerDetalle.Size = new System.Drawing.Size(112, 22);
            this.toolBtVerDetalle.Text = "Mostrar/Ocultar";
            this.toolBtVerDetalle.ToolTipText = "Mostrar/Ocultar Detalle del Pedido";
            this.toolBtVerDetalle.Click += new System.EventHandler(this.toolBtVerDetalle_Click);
            // 
            // toolBtnPantallaCompletaClose
            // 
            this.toolBtnPantallaCompletaClose.Image = global::VenetoDigital.UI.IconosSmall.ic_fullscreen_48px_20;
            this.toolBtnPantallaCompletaClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtnPantallaCompletaClose.Name = "toolBtnPantallaCompletaClose";
            this.toolBtnPantallaCompletaClose.Size = new System.Drawing.Size(124, 22);
            this.toolBtnPantallaCompletaClose.Text = "Pantalla Completa";
            this.toolBtnPantallaCompletaClose.Visible = false;
            this.toolBtnPantallaCompletaClose.Click += new System.EventHandler(this.toolBtnPantallaCompletaClose_Click);
            // 
            // toolBtnPantallaCompleta
            // 
            this.toolBtnPantallaCompleta.Image = global::VenetoDigital.UI.IconosSmall.ic_fullscreen_48px_20;
            this.toolBtnPantallaCompleta.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtnPantallaCompleta.Name = "toolBtnPantallaCompleta";
            this.toolBtnPantallaCompleta.Size = new System.Drawing.Size(124, 20);
            this.toolBtnPantallaCompleta.Text = "Pantalla Completa";
            this.toolBtnPantallaCompleta.Click += new System.EventHandler(this.toolBtnPantallaCompleta_Click);
            // 
            // status
            // 
            this.status.Location = new System.Drawing.Point(0, 454);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(931, 22);
            this.status.TabIndex = 34;
            this.status.Text = "statusStrip1";
            // 
            // spcPedidos
            // 
            this.spcPedidos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spcPedidos.Location = new System.Drawing.Point(12, 28);
            this.spcPedidos.Name = "spcPedidos";
            this.spcPedidos.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcPedidos.Panel1
            // 
            this.spcPedidos.Panel1.Controls.Add(this.txtNumeroMovil);
            this.spcPedidos.Panel1.Controls.Add(this.dtgListado);
            // 
            // spcPedidos.Panel2
            // 
            this.spcPedidos.Panel2.Controls.Add(this.txtItemsPedido);
            this.spcPedidos.Panel2MinSize = 100;
            this.spcPedidos.Size = new System.Drawing.Size(907, 423);
            this.spcPedidos.SplitterDistance = 228;
            this.spcPedidos.SplitterWidth = 10;
            this.spcPedidos.TabIndex = 35;
            // 
            // txtNumeroMovil
            // 
            this.txtNumeroMovil.BackColor = System.Drawing.Color.DarkTurquoise;
            this.txtNumeroMovil.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumeroMovil.Location = new System.Drawing.Point(218, 90);
            this.txtNumeroMovil.MaxLength = 5;
            this.txtNumeroMovil.Name = "txtNumeroMovil";
            this.txtNumeroMovil.Size = new System.Drawing.Size(71, 26);
            this.txtNumeroMovil.TabIndex = 1;
            this.txtNumeroMovil.Visible = false;
            this.txtNumeroMovil.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNumeroMovil_KeyDown);
            // 
            // dtgListado
            // 
            this.dtgListado.AllowUserToAddRows = false;
            this.dtgListado.AllowUserToDeleteRows = false;
            this.dtgListado.AllowUserToOrderColumns = true;
            this.dtgListado.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtgListado.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.IdSistema,
            this.Sistema,
            this.IdMovil,
            this.Telefono,
            this.Cliente,
            this.Domicilio,
            this.FormadePago,
            this.Precio,
            this.ImporteFinal,
            this.Demora,
            this.Precio_Modificado,
            this.Movil,
            this.Estado,
            this.tkt,
            this.IdCliente});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgListado.DefaultCellStyle = dataGridViewCellStyle5;
            this.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgListado.Location = new System.Drawing.Point(0, 0);
            this.dtgListado.MultiSelect = false;
            this.dtgListado.Name = "dtgListado";
            this.dtgListado.ReadOnly = true;
            this.dtgListado.RowHeadersVisible = false;
            this.dtgListado.RowTemplate.Height = 20;
            this.dtgListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListado.Size = new System.Drawing.Size(907, 228);
            this.dtgListado.TabIndex = 0;
            this.dtgListado.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgListado_CellClick);
            this.dtgListado.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dtgListado_DataBindingComplete);
            this.dtgListado.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgListado_RowEnter);
            this.dtgListado.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtgListado_KeyDown);
            this.dtgListado.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dtgListado_KeyPress);
            // 
            // Id
            // 
            this.Id.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Pedido";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Id.Visible = false;
            // 
            // IdSistema
            // 
            this.IdSistema.DataPropertyName = "IdSistema";
            this.IdSistema.HeaderText = "";
            this.IdSistema.Name = "IdSistema";
            this.IdSistema.ReadOnly = true;
            this.IdSistema.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IdSistema.Visible = false;
            // 
            // Sistema
            // 
            this.Sistema.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Sistema.DataPropertyName = "Sistema";
            this.Sistema.HeaderText = "";
            this.Sistema.Name = "Sistema";
            this.Sistema.ReadOnly = true;
            this.Sistema.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Sistema.Width = 5;
            // 
            // IdMovil
            // 
            this.IdMovil.DataPropertyName = "IdMovil";
            this.IdMovil.HeaderText = "IdMovil";
            this.IdMovil.Name = "IdMovil";
            this.IdMovil.ReadOnly = true;
            this.IdMovil.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IdMovil.Visible = false;
            this.IdMovil.Width = 47;
            // 
            // Telefono
            // 
            this.Telefono.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Telefono.DataPropertyName = "telefono";
            this.Telefono.HeaderText = "Telefono";
            this.Telefono.Name = "Telefono";
            this.Telefono.ReadOnly = true;
            this.Telefono.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Telefono.Width = 55;
            // 
            // Cliente
            // 
            this.Cliente.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Cliente.DataPropertyName = "Cliente";
            this.Cliente.HeaderText = "Cliente";
            this.Cliente.Name = "Cliente";
            this.Cliente.ReadOnly = true;
            this.Cliente.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Cliente.Width = 45;
            // 
            // Domicilio
            // 
            this.Domicilio.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Domicilio.DataPropertyName = "Domicilio";
            this.Domicilio.HeaderText = "Domicilio";
            this.Domicilio.Name = "Domicilio";
            this.Domicilio.ReadOnly = true;
            this.Domicilio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Domicilio.Width = 55;
            // 
            // FormadePago
            // 
            this.FormadePago.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.FormadePago.DataPropertyName = "FormadePago";
            this.FormadePago.HeaderText = "Forma de Pago";
            this.FormadePago.Name = "FormadePago";
            this.FormadePago.ReadOnly = true;
            this.FormadePago.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.FormadePago.Width = 85;
            // 
            // Precio
            // 
            this.Precio.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Precio.DataPropertyName = "Precio";
            this.Precio.FillWeight = 50F;
            this.Precio.HeaderText = "Precio";
            this.Precio.MinimumWidth = 50;
            this.Precio.Name = "Precio";
            this.Precio.ReadOnly = true;
            this.Precio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Precio.Width = 50;
            // 
            // ImporteFinal
            // 
            this.ImporteFinal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.ImporteFinal.DataPropertyName = "ImporteFinal";
            this.ImporteFinal.HeaderText = "Importe Final";
            this.ImporteFinal.Name = "ImporteFinal";
            this.ImporteFinal.ReadOnly = true;
            this.ImporteFinal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ImporteFinal.Width = 73;
            // 
            // Demora
            // 
            this.Demora.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Demora.DataPropertyName = "Demora";
            dataGridViewCellStyle2.Format = "00:00:00";
            dataGridViewCellStyle2.NullValue = null;
            this.Demora.DefaultCellStyle = dataGridViewCellStyle2;
            this.Demora.HeaderText = "Demora";
            this.Demora.Name = "Demora";
            this.Demora.ReadOnly = true;
            this.Demora.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Demora.Width = 50;
            // 
            // Precio_Modificado
            // 
            this.Precio_Modificado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Precio_Modificado.DataPropertyName = "Precio_Modificado";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Precio_Modificado.DefaultCellStyle = dataGridViewCellStyle3;
            this.Precio_Modificado.FillWeight = 120F;
            this.Precio_Modificado.HeaderText = "Dtos. y/o Rcgos.";
            this.Precio_Modificado.Name = "Precio_Modificado";
            this.Precio_Modificado.ReadOnly = true;
            this.Precio_Modificado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Precio_Modificado.Width = 94;
            // 
            // Movil
            // 
            this.Movil.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Movil.DataPropertyName = "Movil";
            this.Movil.HeaderText = "Movil";
            this.Movil.Name = "Movil";
            this.Movil.ReadOnly = true;
            this.Movil.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Movil.Width = 38;
            // 
            // Estado
            // 
            this.Estado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Estado.DataPropertyName = "Estado";
            this.Estado.HeaderText = "Estado";
            this.Estado.Name = "Estado";
            this.Estado.ReadOnly = true;
            this.Estado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // tkt
            // 
            this.tkt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.tkt.DataPropertyName = "tkt";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Red;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Red;
            this.tkt.DefaultCellStyle = dataGridViewCellStyle4;
            this.tkt.HeaderText = "";
            this.tkt.Name = "tkt";
            this.tkt.ReadOnly = true;
            this.tkt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tkt.Width = 5;
            // 
            // IdCliente
            // 
            this.IdCliente.DataPropertyName = "IdCliente";
            this.IdCliente.HeaderText = "IdCliente";
            this.IdCliente.Name = "IdCliente";
            this.IdCliente.ReadOnly = true;
            this.IdCliente.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IdCliente.Visible = false;
            this.IdCliente.Width = 73;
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
            this.txtItemsPedido.Size = new System.Drawing.Size(907, 185);
            this.txtItemsPedido.TabIndex = 17;
            this.txtItemsPedido.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 10000;
            // 
            // bWorkerActualizarStock
            // 
            this.bWorkerActualizarStock.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bWorkerActualizarStock_DoWork);
            // 
            // backgroundWorkerPedidos
            // 
            this.backgroundWorkerPedidos.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerPedidos_DoWork);
            // 
            // frmAsignarPedidosMovil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(931, 476);
            this.Controls.Add(this.spcPedidos);
            this.Controls.Add(this.status);
            this.Controls.Add(this.toolStripAsignar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmAsignarPedidosMovil";
            this.ShowIcon = false;
            this.Text = "Asignacion de Pedidos";
            this.Load += new System.EventHandler(this.AsignarPedidosMovil_Load);
            this.Enter += new System.EventHandler(this.frmAsignarPedidosMovil_Enter);
            this.Leave += new System.EventHandler(this.frmAsignarPedidosMovil_Leave);
            this.toolStripAsignar.ResumeLayout(false);
            this.toolStripAsignar.PerformLayout();
            this.spcPedidos.Panel1.ResumeLayout(false);
            this.spcPedidos.Panel1.PerformLayout();
            this.spcPedidos.Panel2.ResumeLayout(false);
            this.spcPedidos.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcPedidos)).EndInit();
            this.spcPedidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripPanel BottomToolStripPanel;
        private System.Windows.Forms.ToolStripPanel TopToolStripPanel;
        private System.Windows.Forms.ToolStripPanel RightToolStripPanel;
        private System.Windows.Forms.ToolStripPanel LeftToolStripPanel;
        private System.Windows.Forms.ToolStripContentPanel ContentPanel;
        private ControlesVD.GrillaStandard dtgListado;
        private System.Windows.Forms.ToolStrip toolStripAsignar;
        private System.Windows.Forms.ToolStripButton toolStripButtonRefrescar;
        private System.Windows.Forms.ToolStripButton toolStripButtonAsignar;
        private System.Windows.Forms.ToolStripButton toolStripButtonCancelar;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.StatusStrip status;
        private ControlesVD.TextBoxStandard txtItemsPedido;
        private System.Windows.Forms.SplitContainer spcPedidos;
        private ControlesVD.TextBoxStandardOnlyNumbers txtNumeroMovil;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripButton lblCancelarPedido;
        private System.ComponentModel.BackgroundWorker bWorkerActualizarStock;
        private System.ComponentModel.BackgroundWorker backgroundWorkerPedidos;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton btnIntervalo;
        private System.Windows.Forms.ToolStripButton btnDesmarcar;
        private System.Windows.Forms.ToolStripButton toolBtnMapa;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton toolBtVerDetalle;
        private System.Windows.Forms.ToolStripButton toolBtnPantallaCompleta;
        private System.Windows.Forms.ToolStripButton toolBtnPantallaCompletaClose;
        private System.Windows.Forms.ToolStripLabel tslSeparador;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdSistema;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sistema;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdMovil;
        private System.Windows.Forms.DataGridViewTextBoxColumn Telefono;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn Domicilio;
        private System.Windows.Forms.DataGridViewTextBoxColumn FormadePago;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn ImporteFinal;
        private System.Windows.Forms.DataGridViewTextBoxColumn Demora;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio_Modificado;
        private System.Windows.Forms.DataGridViewTextBoxColumn Movil;
        private System.Windows.Forms.DataGridViewTextBoxColumn Estado;
        private System.Windows.Forms.DataGridViewTextBoxColumn tkt;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdCliente;
    }
}