namespace VenetoDigital.UI.Pedidos
{
    partial class frmPedidos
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPedidos));
            this.ctxMenuOpcionesPedidos = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuItemConfirmarPedido = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemCancelarPedido = new System.Windows.Forms.ToolStripMenuItem();
            this.statusTolBar = new System.Windows.Forms.StatusStrip();
            this.lblF1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblF2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblF3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblF4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblF5 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblCancelar = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblF9 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblF10 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblRanking = new System.Windows.Forms.ToolStripStatusLabel();
            this.printDocumentComanda = new System.Drawing.Printing.PrintDocument();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnMapaCliente = new System.Windows.Forms.Button();
            this.txtDomicilioCalle = new System.Windows.Forms.TextBox();
            this.txtDatosGenerales = new System.Windows.Forms.RichTextBox();
            this.txtTelefono = new VenetoDigital.UI.ControlesVD.TextBoxStandardOnlyNumbers();
            this.txtApellido = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.toolStripClientes = new System.Windows.Forms.ToolStrip();
            this.toolBtnBuscarCliente = new System.Windows.Forms.ToolStripButton();
            this.toolBtnDatosCliente = new System.Windows.Forms.ToolStripButton();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.toolPedidosProgramados = new System.Windows.Forms.ToolStrip();
            this.btnPedidosProgramados = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolbtnRefrescar = new System.Windows.Forms.ToolStripButton();
            this.toolMenuMedio = new System.Windows.Forms.ToolStrip();
            this.toolBtnNuevoPedido = new System.Windows.Forms.ToolStripButton();
            this.toolBtnEditarPedido = new System.Windows.Forms.ToolStripButton();
            this.btnCancelarPedido = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolBtnPrecios = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolBtnMapa = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolBtnFacturar = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolBtnImprimirComanda = new System.Windows.Forms.ToolStripButton();
            this.PanelPedidos = new System.Windows.Forms.Panel();
            this.dtgPedidos = new System.Windows.Forms.DataGridView();
            this.txtItemsPedido = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.backgroundWorkerPedidos = new System.ComponentModel.BackgroundWorker();
            this.bWorkerActualizarStock = new System.ComponentModel.BackgroundWorker();
            this.bgwImprimirComanda = new System.ComponentModel.BackgroundWorker();
            this.bgwAvisoPapel = new System.ComponentModel.BackgroundWorker();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdSistema = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sistema = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TelefonoCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClienteCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Domicilio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaCargaPedido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FormadePago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ImporteFinal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioModificado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Estado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ctxMenuOpcionesPedidos.SuspendLayout();
            this.statusTolBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.toolStripClientes.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.toolPedidosProgramados.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.toolMenuMedio.SuspendLayout();
            this.PanelPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgPedidos)).BeginInit();
            this.SuspendLayout();
            // 
            // ctxMenuOpcionesPedidos
            // 
            this.ctxMenuOpcionesPedidos.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemConfirmarPedido,
            this.menuItemCancelarPedido});
            this.ctxMenuOpcionesPedidos.Name = "ctxMenuOpcionesPedidos";
            this.ctxMenuOpcionesPedidos.Size = new System.Drawing.Size(169, 48);
            this.ctxMenuOpcionesPedidos.Opening += new System.ComponentModel.CancelEventHandler(this.ctxMenuOpcionesPedidos_Opening);
            // 
            // menuItemConfirmarPedido
            // 
            this.menuItemConfirmarPedido.Name = "menuItemConfirmarPedido";
            this.menuItemConfirmarPedido.Size = new System.Drawing.Size(168, 22);
            this.menuItemConfirmarPedido.Text = "Confirmar Pedido";
            // 
            // menuItemCancelarPedido
            // 
            this.menuItemCancelarPedido.Name = "menuItemCancelarPedido";
            this.menuItemCancelarPedido.Size = new System.Drawing.Size(168, 22);
            this.menuItemCancelarPedido.Text = "Cancelar Pedido";
            // 
            // statusTolBar
            // 
            this.statusTolBar.BackColor = System.Drawing.SystemColors.Control;
            this.statusTolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblF1,
            this.lblF2,
            this.lblF3,
            this.lblF4,
            this.lblF5,
            this.lblCancelar,
            this.lblF9,
            this.lblF10,
            this.lblRanking});
            this.statusTolBar.Location = new System.Drawing.Point(0, 572);
            this.statusTolBar.Name = "statusTolBar";
            this.statusTolBar.Size = new System.Drawing.Size(989, 22);
            this.statusTolBar.TabIndex = 10;
            this.statusTolBar.Text = "statusStrip1";
            // 
            // lblF1
            // 
            this.lblF1.Name = "lblF1";
            this.lblF1.Size = new System.Drawing.Size(113, 17);
            this.lblF1.Text = "[ F1-Nuevo Pedido ]";
            // 
            // lblF2
            // 
            this.lblF2.Name = "lblF2";
            this.lblF2.Size = new System.Drawing.Size(113, 17);
            this.lblF2.Text = "[ F2-Buscar Cliente ]";
            // 
            // lblF3
            // 
            this.lblF3.Name = "lblF3";
            this.lblF3.Size = new System.Drawing.Size(129, 17);
            this.lblF3.Text = "[ F3-Modificar Pedido ]";
            // 
            // lblF4
            // 
            this.lblF4.BackColor = System.Drawing.SystemColors.Menu;
            this.lblF4.Name = "lblF4";
            this.lblF4.Size = new System.Drawing.Size(181, 17);
            this.lblF4.Text = "[ F4-Datos Cliente Seleccionado ]";
            // 
            // lblF5
            // 
            this.lblF5.Name = "lblF5";
            this.lblF5.Size = new System.Drawing.Size(143, 17);
            this.lblF5.Text = "[ F5-Recepcionar Pedido ]";
            // 
            // lblCancelar
            // 
            this.lblCancelar.Name = "lblCancelar";
            this.lblCancelar.Size = new System.Drawing.Size(136, 17);
            this.lblCancelar.Text = "[ Supr-Cancelar Pedido ]";
            // 
            // lblF9
            // 
            this.lblF9.Name = "lblF9";
            this.lblF9.Size = new System.Drawing.Size(81, 17);
            this.lblF9.Text = "[ F9-Facturar ]";
            // 
            // lblF10
            // 
            this.lblF10.Name = "lblF10";
            this.lblF10.Size = new System.Drawing.Size(139, 15);
            this.lblF10.Text = "[F10-Imprimir Comanda]";
            this.lblF10.Visible = false;
            // 
            // lblRanking
            // 
            this.lblRanking.Image = global::VenetoDigital.UI.IconosSmall._1star;
            this.lblRanking.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblRanking.Name = "lblRanking";
            this.lblRanking.Size = new System.Drawing.Size(83, 16);
            this.lblRanking.Text = "F6-Ranking";
            this.lblRanking.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.Transparent;
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.SystemColors.Control;
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            this.splitContainer1.Panel1.Controls.Add(this.toolStripClientes);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox5);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.SystemColors.Control;
            this.splitContainer1.Panel2.Controls.Add(this.txtItemsPedido);
            this.splitContainer1.Size = new System.Drawing.Size(989, 572);
            this.splitContainer1.SplitterDistance = 800;
            this.splitContainer1.SplitterWidth = 10;
            this.splitContainer1.TabIndex = 11;
            this.splitContainer1.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.btnMapaCliente);
            this.groupBox1.Controls.Add(this.txtDomicilioCalle);
            this.groupBox1.Controls.Add(this.txtDatosGenerales);
            this.groupBox1.Controls.Add(this.txtTelefono);
            this.groupBox1.Controls.Add(this.txtApellido);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 28);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(781, 176);
            this.groupBox1.TabIndex = 56;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Datos Cliente";
            // 
            // btnMapaCliente
            // 
            this.btnMapaCliente.BackColor = System.Drawing.Color.White;
            this.btnMapaCliente.Image = global::VenetoDigital.UI.IconosSmall.bm3;
            this.btnMapaCliente.Location = new System.Drawing.Point(142, 16);
            this.btnMapaCliente.Name = "btnMapaCliente";
            this.btnMapaCliente.Size = new System.Drawing.Size(44, 52);
            this.btnMapaCliente.TabIndex = 22;
            this.btnMapaCliente.UseVisualStyleBackColor = false;
            this.btnMapaCliente.Visible = false;
            this.btnMapaCliente.Click += new System.EventHandler(this.btnMapaCliente_Click);
            // 
            // txtDomicilioCalle
            // 
            this.txtDomicilioCalle.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDomicilioCalle.Location = new System.Drawing.Point(9, 74);
            this.txtDomicilioCalle.Name = "txtDomicilioCalle";
            this.txtDomicilioCalle.Size = new System.Drawing.Size(177, 20);
            this.txtDomicilioCalle.TabIndex = 1;
            this.txtDomicilioCalle.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDomicilioCalle_KeyDown);
            // 
            // txtDatosGenerales
            // 
            this.txtDatosGenerales.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDatosGenerales.BackColor = System.Drawing.Color.White;
            this.txtDatosGenerales.Location = new System.Drawing.Point(192, 16);
            this.txtDatosGenerales.Name = "txtDatosGenerales";
            this.txtDatosGenerales.ReadOnly = true;
            this.txtDatosGenerales.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.txtDatosGenerales.ShortcutsEnabled = false;
            this.txtDatosGenerales.Size = new System.Drawing.Size(583, 149);
            this.txtDatosGenerales.TabIndex = 21;
            this.txtDatosGenerales.TabStop = false;
            this.txtDatosGenerales.Text = "";
            // 
            // txtTelefono
            // 
            this.txtTelefono.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTelefono.Location = new System.Drawing.Point(9, 33);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(126, 20);
            this.txtTelefono.TabIndex = 0;
            this.txtTelefono.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTelefono_KeyDown);
            // 
            // txtApellido
            // 
            this.txtApellido.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtApellido.Location = new System.Drawing.Point(9, 113);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(177, 20);
            this.txtApellido.TabIndex = 3;
            this.txtApellido.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtApellido_KeyDown);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Domicilio: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 97);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Apellido/Nombre: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Telefono: ";
            // 
            // toolStripClientes
            // 
            this.toolStripClientes.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStripClientes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolBtnBuscarCliente,
            this.toolBtnDatosCliente});
            this.toolStripClientes.Location = new System.Drawing.Point(0, 0);
            this.toolStripClientes.Name = "toolStripClientes";
            this.toolStripClientes.Size = new System.Drawing.Size(796, 31);
            this.toolStripClientes.TabIndex = 58;
            this.toolStripClientes.Text = "toolStrip1";
            // 
            // toolBtnBuscarCliente
            // 
            this.toolBtnBuscarCliente.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolBtnBuscarCliente.Image = global::VenetoDigital.UI.IconosSmall.BuscarCliente24;
            this.toolBtnBuscarCliente.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtnBuscarCliente.Name = "toolBtnBuscarCliente";
            this.toolBtnBuscarCliente.Size = new System.Drawing.Size(28, 28);
            this.toolBtnBuscarCliente.Text = "Buscar Cliente";
            this.toolBtnBuscarCliente.Click += new System.EventHandler(this.toolBtnBuscarCliente_Click);
            // 
            // toolBtnDatosCliente
            // 
            this.toolBtnDatosCliente.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolBtnDatosCliente.Image = global::VenetoDigital.UI.IconosSmall.InfoCliente24;
            this.toolBtnDatosCliente.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtnDatosCliente.Name = "toolBtnDatosCliente";
            this.toolBtnDatosCliente.Size = new System.Drawing.Size(28, 28);
            this.toolBtnDatosCliente.Text = "Datos Cliente Seleccionado";
            this.toolBtnDatosCliente.Click += new System.EventHandler(this.toolBtnDatosCliente_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.groupBox5.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox5.Controls.Add(this.toolPedidosProgramados);
            this.groupBox5.Controls.Add(this.toolStrip1);
            this.groupBox5.Controls.Add(this.toolMenuMedio);
            this.groupBox5.Controls.Add(this.PanelPedidos);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(12, 210);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(781, 355);
            this.groupBox5.TabIndex = 57;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Pedidos";
            // 
            // toolPedidosProgramados
            // 
            this.toolPedidosProgramados.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.toolPedidosProgramados.Dock = System.Windows.Forms.DockStyle.None;
            this.toolPedidosProgramados.ImageScalingSize = new System.Drawing.Size(26, 26);
            this.toolPedidosProgramados.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnPedidosProgramados});
            this.toolPedidosProgramados.Location = new System.Drawing.Point(733, 16);
            this.toolPedidosProgramados.Name = "toolPedidosProgramados";
            this.toolPedidosProgramados.Size = new System.Drawing.Size(42, 33);
            this.toolPedidosProgramados.TabIndex = 16;
            this.toolPedidosProgramados.Text = "toolStrip2";
            this.toolPedidosProgramados.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.toolPedidosProgramados_ItemClicked);
            // 
            // btnPedidosProgramados
            // 
            this.btnPedidosProgramados.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnPedidosProgramados.Image = global::VenetoDigital.UI.Iconos.Clock2;
            this.btnPedidosProgramados.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnPedidosProgramados.Name = "btnPedidosProgramados";
            this.btnPedidosProgramados.Size = new System.Drawing.Size(30, 30);
            this.btnPedidosProgramados.Text = "Pedidos Programados";
            this.btnPedidosProgramados.ToolTipText = "Pedidos Programados";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(26, 26);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolbtnRefrescar});
            this.toolStrip1.Location = new System.Drawing.Point(290, 16);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(42, 33);
            this.toolStrip1.TabIndex = 15;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolbtnRefrescar
            // 
            this.toolbtnRefrescar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolbtnRefrescar.Image = global::VenetoDigital.UI.Iconos.Refresh32x32;
            this.toolbtnRefrescar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolbtnRefrescar.Name = "toolbtnRefrescar";
            this.toolbtnRefrescar.Size = new System.Drawing.Size(30, 30);
            this.toolbtnRefrescar.Text = "Refrescar Pedidos";
            this.toolbtnRefrescar.ToolTipText = "Refrescar Pedidos";
            this.toolbtnRefrescar.Click += new System.EventHandler(this.toolbtnRefrescar_Click);
            // 
            // toolMenuMedio
            // 
            this.toolMenuMedio.Dock = System.Windows.Forms.DockStyle.None;
            this.toolMenuMedio.ImageScalingSize = new System.Drawing.Size(26, 26);
            this.toolMenuMedio.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolBtnNuevoPedido,
            this.toolBtnEditarPedido,
            this.btnCancelarPedido,
            this.toolStripSeparator1,
            this.toolBtnPrecios,
            this.toolStripSeparator2,
            this.toolBtnMapa,
            this.toolStripSeparator3,
            this.toolBtnFacturar,
            this.toolStripSeparator4,
            this.toolBtnImprimirComanda});
            this.toolMenuMedio.Location = new System.Drawing.Point(9, 16);
            this.toolMenuMedio.Name = "toolMenuMedio";
            this.toolMenuMedio.Size = new System.Drawing.Size(246, 33);
            this.toolMenuMedio.TabIndex = 14;
            this.toolMenuMedio.Text = "toolStrip1";
            // 
            // toolBtnNuevoPedido
            // 
            this.toolBtnNuevoPedido.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolBtnNuevoPedido.Image = global::VenetoDigital.UI.Iconos.NuevoPedido;
            this.toolBtnNuevoPedido.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtnNuevoPedido.Name = "toolBtnNuevoPedido";
            this.toolBtnNuevoPedido.Size = new System.Drawing.Size(30, 30);
            this.toolBtnNuevoPedido.Text = "Nuevo Pedido a confirmar";
            this.toolBtnNuevoPedido.ToolTipText = "Nuevo Pedido a confirmar";
            this.toolBtnNuevoPedido.Click += new System.EventHandler(this.toolBtnNuevoPedido_Click);
            // 
            // toolBtnEditarPedido
            // 
            this.toolBtnEditarPedido.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolBtnEditarPedido.Image = global::VenetoDigital.UI.Iconos.EditarPedido;
            this.toolBtnEditarPedido.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtnEditarPedido.Name = "toolBtnEditarPedido";
            this.toolBtnEditarPedido.Size = new System.Drawing.Size(30, 30);
            this.toolBtnEditarPedido.Text = "Modificar Pedido";
            this.toolBtnEditarPedido.Click += new System.EventHandler(this.toolBtnEditarPedido_Click);
            // 
            // btnCancelarPedido
            // 
            this.btnCancelarPedido.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnCancelarPedido.Image = global::VenetoDigital.UI.Iconos.CancelarPedido;
            this.btnCancelarPedido.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnCancelarPedido.Name = "btnCancelarPedido";
            this.btnCancelarPedido.Size = new System.Drawing.Size(30, 30);
            this.btnCancelarPedido.Text = "Cancelar Pedido";
            this.btnCancelarPedido.ToolTipText = "Cancelar Pedido";
            this.btnCancelarPedido.Click += new System.EventHandler(this.toolBtnCancelarPedido_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 33);
            // 
            // toolBtnPrecios
            // 
            this.toolBtnPrecios.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolBtnPrecios.Image = global::VenetoDigital.UI.Iconos.VerPrecios;
            this.toolBtnPrecios.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtnPrecios.Name = "toolBtnPrecios";
            this.toolBtnPrecios.Size = new System.Drawing.Size(30, 30);
            this.toolBtnPrecios.Text = "Consulta de precios";
            this.toolBtnPrecios.ToolTipText = "Consulta de precios";
            this.toolBtnPrecios.Click += new System.EventHandler(this.toolBtnPrecios_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 33);
            // 
            // toolBtnMapa
            // 
            this.toolBtnMapa.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolBtnMapa.Image = global::VenetoDigital.UI.Iconos.Mapa;
            this.toolBtnMapa.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtnMapa.Name = "toolBtnMapa";
            this.toolBtnMapa.Size = new System.Drawing.Size(30, 30);
            this.toolBtnMapa.Text = "Mapa";
            this.toolBtnMapa.ToolTipText = "Mapa";
            this.toolBtnMapa.Click += new System.EventHandler(this.toolBtnMapa_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 33);
            // 
            // toolBtnFacturar
            // 
            this.toolBtnFacturar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolBtnFacturar.Image = global::VenetoDigital.UI.Iconos.Factura3;
            this.toolBtnFacturar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtnFacturar.Name = "toolBtnFacturar";
            this.toolBtnFacturar.Size = new System.Drawing.Size(30, 30);
            this.toolBtnFacturar.Text = "Facturar";
            this.toolBtnFacturar.Click += new System.EventHandler(this.toolBtnFacturar_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 33);
            // 
            // toolBtnImprimirComanda
            // 
            this.toolBtnImprimirComanda.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolBtnImprimirComanda.Image = global::VenetoDigital.UI.Iconos.Printer;
            this.toolBtnImprimirComanda.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolBtnImprimirComanda.Name = "toolBtnImprimirComanda";
            this.toolBtnImprimirComanda.Size = new System.Drawing.Size(30, 30);
            this.toolBtnImprimirComanda.Text = "Imprimir Comanda";
            this.toolBtnImprimirComanda.Click += new System.EventHandler(this.toolBtnImprimirComanda_Click);
            // 
            // PanelPedidos
            // 
            this.PanelPedidos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PanelPedidos.Controls.Add(this.dtgPedidos);
            this.PanelPedidos.Location = new System.Drawing.Point(9, 57);
            this.PanelPedidos.Name = "PanelPedidos";
            this.PanelPedidos.Size = new System.Drawing.Size(766, 292);
            this.PanelPedidos.TabIndex = 11;
            // 
            // dtgPedidos
            // 
            this.dtgPedidos.AllowUserToAddRows = false;
            this.dtgPedidos.AllowUserToDeleteRows = false;
            this.dtgPedidos.AllowUserToOrderColumns = true;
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
            this.IdSistema,
            this.Sistema,
            this.TelefonoCol,
            this.IdCliente,
            this.ClienteCol,
            this.Domicilio,
            this.FechaCargaPedido,
            this.FormadePago,
            this.Precio,
            this.ImporteFinal,
            this.PrecioModificado,
            this.Estado,
            this.IdEstado});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgPedidos.DefaultCellStyle = dataGridViewCellStyle3;
            this.dtgPedidos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgPedidos.Location = new System.Drawing.Point(0, 0);
            this.dtgPedidos.MultiSelect = false;
            this.dtgPedidos.Name = "dtgPedidos";
            this.dtgPedidos.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgPedidos.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dtgPedidos.RowHeadersVisible = false;
            this.dtgPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgPedidos.Size = new System.Drawing.Size(766, 292);
            this.dtgPedidos.StandardTab = true;
            this.dtgPedidos.TabIndex = 4;
            this.dtgPedidos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgPedidos_CellDoubleClick);
            this.dtgPedidos.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dtgPedidos_DataBindingComplete_1);
            this.dtgPedidos.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgPedidos_RowEnter);
            this.dtgPedidos.RowLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgPedidos_RowLeave);
            this.dtgPedidos.SelectionChanged += new System.EventHandler(this.dtgPedidos_SelectionChanged);
            this.dtgPedidos.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtgPedidos_KeyDown);
            // 
            // txtItemsPedido
            // 
            this.txtItemsPedido.BackColor = System.Drawing.Color.White;
            this.txtItemsPedido.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemsPedido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtItemsPedido.Location = new System.Drawing.Point(0, 0);
            this.txtItemsPedido.Multiline = true;
            this.txtItemsPedido.Name = "txtItemsPedido";
            this.txtItemsPedido.ReadOnly = true;
            this.txtItemsPedido.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtItemsPedido.Size = new System.Drawing.Size(175, 568);
            this.txtItemsPedido.TabIndex = 17;
            this.txtItemsPedido.TabStop = false;
            // 
            // backgroundWorkerPedidos
            // 
            this.backgroundWorkerPedidos.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerPedidos_DoWork);
            // 
            // bWorkerActualizarStock
            // 
            this.bWorkerActualizarStock.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bWorkerActualizarStock_DoWork);
            // 
            // bgwImprimirComanda
            // 
            this.bgwImprimirComanda.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgwImprimirComanda_DoWork);
            // 
            // bgwAvisoPapel
            // 
            this.bgwAvisoPapel.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgwAvisoPapel_DoWork);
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
            this.ClienteCol.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ClienteCol.DataPropertyName = "ClienteCol";
            this.ClienteCol.HeaderText = "Cliente";
            this.ClienteCol.Name = "ClienteCol";
            this.ClienteCol.ReadOnly = true;
            this.ClienteCol.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ClienteCol.Width = 45;
            // 
            // Domicilio
            // 
            this.Domicilio.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Domicilio.DataPropertyName = "Domicilio";
            this.Domicilio.HeaderText = "Domicilio";
            this.Domicilio.Name = "Domicilio";
            this.Domicilio.ReadOnly = true;
            this.Domicilio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
            // Precio
            // 
            this.Precio.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Precio.DataPropertyName = "Precio";
            this.Precio.HeaderText = "Precio";
            this.Precio.Name = "Precio";
            this.Precio.ReadOnly = true;
            this.Precio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Precio.Width = 43;
            // 
            // ImporteFinal
            // 
            this.ImporteFinal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ImporteFinal.DataPropertyName = "ImporteFinal";
            this.ImporteFinal.HeaderText = "Importe Final";
            this.ImporteFinal.Name = "ImporteFinal";
            this.ImporteFinal.ReadOnly = true;
            this.ImporteFinal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ImporteFinal.Width = 73;
            // 
            // PrecioModificado
            // 
            this.PrecioModificado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.PrecioModificado.DataPropertyName = "PrecioModificado";
            this.PrecioModificado.HeaderText = "Dtos/Rgos";
            this.PrecioModificado.Name = "PrecioModificado";
            this.PrecioModificado.ReadOnly = true;
            this.PrecioModificado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PrecioModificado.Visible = false;
            this.PrecioModificado.Width = 65;
            // 
            // Estado
            // 
            this.Estado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Estado.DataPropertyName = "Estado";
            this.Estado.HeaderText = "Estado";
            this.Estado.Name = "Estado";
            this.Estado.ReadOnly = true;
            this.Estado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Estado.Width = 46;
            // 
            // IdEstado
            // 
            this.IdEstado.DataPropertyName = "IdEstado";
            this.IdEstado.HeaderText = "IdEstado";
            this.IdEstado.Name = "IdEstado";
            this.IdEstado.ReadOnly = true;
            this.IdEstado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IdEstado.Visible = false;
            // 
            // frmPedidos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(989, 594);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.statusTolBar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmPedidos";
            this.Text = "Recepcion de Pedidos";
            this.Load += new System.EventHandler(this.frmPedidos_Load);
            this.Shown += new System.EventHandler(this.frmPedidos_Shown);
            this.Enter += new System.EventHandler(this.frmPedidos_Enter);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPedidos_KeyDown);
            this.ctxMenuOpcionesPedidos.ResumeLayout(false);
            this.statusTolBar.ResumeLayout(false);
            this.statusTolBar.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.toolStripClientes.ResumeLayout(false);
            this.toolStripClientes.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.toolPedidosProgramados.ResumeLayout(false);
            this.toolPedidosProgramados.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.toolMenuMedio.ResumeLayout(false);
            this.toolMenuMedio.PerformLayout();
            this.PanelPedidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgPedidos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip ctxMenuOpcionesPedidos;
        private System.Windows.Forms.ToolStripMenuItem menuItemConfirmarPedido;
        private System.Windows.Forms.ToolStripMenuItem menuItemCancelarPedido;
        private System.Windows.Forms.StatusStrip statusTolBar;
        private System.Windows.Forms.ToolStripStatusLabel lblF5;
        private System.Windows.Forms.ToolStripStatusLabel lblF9;
        private System.Windows.Forms.ToolStripStatusLabel lblF1;
        private System.Windows.Forms.ToolStripStatusLabel lblF4;
        private System.Windows.Forms.ToolStripStatusLabel lblF3;
        private System.Drawing.Printing.PrintDocument printDocumentComanda;
        private System.Windows.Forms.ToolStripStatusLabel lblF10;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Panel PanelPedidos;
        private System.Windows.Forms.DataGridView dtgPedidos;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtDomicilioCalle;
        private System.Windows.Forms.RichTextBox txtDatosGenerales;
        private ControlesVD.TextBoxStandardOnlyNumbers txtTelefono;
        private ControlesVD.TextBoxStandard txtApellido;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorkerPedidos;
        private System.ComponentModel.BackgroundWorker bWorkerActualizarStock;
        private System.Windows.Forms.ToolStripStatusLabel lblCancelar;
        private System.Windows.Forms.ToolStripStatusLabel lblF2;
        private System.ComponentModel.BackgroundWorker bgwImprimirComanda;
        private System.Windows.Forms.ToolStrip toolMenuMedio;
        private System.Windows.Forms.ToolStripButton toolBtnNuevoPedido;
        private System.Windows.Forms.ToolStripButton toolBtnPrecios;
        private System.Windows.Forms.ToolStripButton toolBtnMapa;
        private System.Windows.Forms.ToolStripButton btnCancelarPedido;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStrip toolStripClientes;
        private System.Windows.Forms.ToolStripButton toolBtnBuscarCliente;
        private System.Windows.Forms.ToolStripButton toolBtnDatosCliente;
        private System.Windows.Forms.ToolStripButton toolBtnEditarPedido;
        private System.Windows.Forms.ToolStripButton toolBtnFacturar;
        private ControlesVD.TextBoxStandard txtItemsPedido;
        private System.Windows.Forms.ToolStripButton toolBtnImprimirComanda;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolbtnRefrescar;
        private System.Windows.Forms.ToolStrip toolPedidosProgramados;
        private System.Windows.Forms.ToolStripButton btnPedidosProgramados;
        private System.Windows.Forms.ToolStripStatusLabel lblRanking;
        private System.Windows.Forms.Button btnMapaCliente;
        private System.ComponentModel.BackgroundWorker bgwAvisoPapel;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdSistema;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sistema;
        private System.Windows.Forms.DataGridViewTextBoxColumn TelefonoCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClienteCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn Domicilio;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaCargaPedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn FormadePago;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn ImporteFinal;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioModificado;
        private System.Windows.Forms.DataGridViewTextBoxColumn Estado;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdEstado;
    }
}