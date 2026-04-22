namespace VenetoDigital.UI.Pedidos
{
    partial class frmNuevoPedido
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
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label obsevacionesLabel;
            System.Windows.Forms.Label label4;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNuevoPedido));
            this.btnBuscarProductos = new System.Windows.Forms.Button();
            this.gbItems = new System.Windows.Forms.GroupBox();
            this.txtObservacionItemPedido = new System.Windows.Forms.TextBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.txtCodProducto = new System.Windows.Forms.TextBox();
            this.status = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblCC = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblSeparador = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblMercadoPago = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblCliente = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblGustos = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblRetiro = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblPentrega = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblRanking = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblProducto = new System.Windows.Forms.Label();
            this.gbGustos = new System.Windows.Forms.GroupBox();
            this.obsevacionesTextBox = new System.Windows.Forms.TextBox();
            this.btnPromociones = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblPrecioTotal = new System.Windows.Forms.TextBox();
            this.btnPagoTarjeta = new System.Windows.Forms.Button();
            this.gbDatosCliente = new System.Windows.Forms.GroupBox();
            this.lblDatosPedidoCliente = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblEstadoPedido = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lblFormadePago = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lblImagenAdvertencia = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.pbDetalle = new System.Windows.Forms.PictureBox();
            this.ttDetalle = new System.Windows.Forms.ToolTip(this.components);
            this.bgwImprimirComanda = new System.ComponentModel.BackgroundWorker();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cmbSistemas = new System.Windows.Forms.ComboBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblMPEfectivo = new System.Windows.Forms.Label();
            this.txtPrecio = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.cmbLista = new VenetoDigital.UI.ControlesVD.ComboBoxListaPrecios();
            this.dtgGustos = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.NombreGusto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCantidad = new VenetoDigital.UI.ControlesVD.TextBoxStandardOnlyNumbers();
            this.itemPedidoGrillaStandard = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioModificado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioUnitario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ObservacionItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtMPEfectivo = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            obsevacionesLabel = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            this.gbItems.SuspendLayout();
            this.status.SuspendLayout();
            this.gbGustos.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.gbDatosCliente.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetalle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgGustos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemPedidoGrillaStandard)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(26, 121);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(81, 13);
            label1.TabIndex = 18;
            label1.Text = "Cod. Producto: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(123, 120);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(55, 13);
            label2.TabIndex = 25;
            label2.Text = "Cantidad: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(192, 120);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(43, 13);
            label3.TabIndex = 27;
            label3.Text = "Precio: ";
            // 
            // obsevacionesLabel
            // 
            obsevacionesLabel.Location = new System.Drawing.Point(12, 538);
            obsevacionesLabel.Name = "obsevacionesLabel";
            obsevacionesLabel.Size = new System.Drawing.Size(88, 43);
            obsevacionesLabel.TabIndex = 42;
            obsevacionesLabel.Text = "Obsevaciones Generales Pedido:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(375, 115);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(96, 13);
            label4.TabIndex = 60;
            label4.Text = "Observación Item: ";
            // 
            // btnBuscarProductos
            // 
            this.btnBuscarProductos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarProductos.Location = new System.Drawing.Point(617, 183);
            this.btnBuscarProductos.Name = "btnBuscarProductos";
            this.btnBuscarProductos.Size = new System.Drawing.Size(98, 34);
            this.btnBuscarProductos.TabIndex = 11;
            this.btnBuscarProductos.TabStop = false;
            this.btnBuscarProductos.Text = "Buscar Productos (F8)";
            this.btnBuscarProductos.UseVisualStyleBackColor = true;
            this.btnBuscarProductos.Click += new System.EventHandler(this.btnBuscarProductos_Click);
            // 
            // gbItems
            // 
            this.gbItems.Controls.Add(this.itemPedidoGrillaStandard);
            this.gbItems.Location = new System.Drawing.Point(9, 224);
            this.gbItems.Name = "gbItems";
            this.gbItems.Size = new System.Drawing.Size(640, 311);
            this.gbItems.TabIndex = 2;
            this.gbItems.TabStop = false;
            this.gbItems.Text = "Items";
            // 
            // txtObservacionItemPedido
            // 
            this.txtObservacionItemPedido.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObservacionItemPedido.BackColor = System.Drawing.Color.White;
            this.txtObservacionItemPedido.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtObservacionItemPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtObservacionItemPedido.ForeColor = System.Drawing.Color.Black;
            this.txtObservacionItemPedido.Location = new System.Drawing.Point(247, 131);
            this.txtObservacionItemPedido.MaxLength = 500;
            this.txtObservacionItemPedido.Multiline = true;
            this.txtObservacionItemPedido.Name = "txtObservacionItemPedido";
            this.txtObservacionItemPedido.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservacionItemPedido.Size = new System.Drawing.Size(353, 92);
            this.txtObservacionItemPedido.TabIndex = 3;
            this.txtObservacionItemPedido.TabStop = false;
            this.txtObservacionItemPedido.Enter += new System.EventHandler(this.txtObservacionItemPedido_Enter);
            this.txtObservacionItemPedido.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtObservacionItemPedido_KeyDown);
            this.txtObservacionItemPedido.Leave += new System.EventHandler(this.txtObservacionItemPedido_Leave);
            // 
            // btnAceptar
            // 
            this.btnAceptar.BackColor = System.Drawing.Color.White;
            this.btnAceptar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAceptar.ForeColor = System.Drawing.Color.Black;
            this.btnAceptar.Location = new System.Drawing.Point(718, 541);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(215, 37);
            this.btnAceptar.TabIndex = 1;
            this.btnAceptar.Text = "Guardar";
            this.btnAceptar.UseVisualStyleBackColor = false;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            this.btnAceptar.Enter += new System.EventHandler(this.btnAceptar_Enter);
            this.btnAceptar.Leave += new System.EventHandler(this.btnAceptar_Leave);
            // 
            // txtCodProducto
            // 
            this.txtCodProducto.BackColor = System.Drawing.Color.White;
            this.txtCodProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodProducto.ForeColor = System.Drawing.Color.Black;
            this.txtCodProducto.Location = new System.Drawing.Point(16, 137);
            this.txtCodProducto.Name = "txtCodProducto";
            this.txtCodProducto.Size = new System.Drawing.Size(101, 26);
            this.txtCodProducto.TabIndex = 0;
            this.txtCodProducto.Enter += new System.EventHandler(this.txtCodProducto_Enter);
            this.txtCodProducto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCodProducto_KeyDown);
            this.txtCodProducto.Leave += new System.EventHandler(this.txtCodProducto_Leave);
            // 
            // status
            // 
            this.status.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.status.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel3,
            this.toolStripStatusLabel2,
            this.lblCC,
            this.lblSeparador,
            this.lblMercadoPago,
            this.lblCliente,
            this.lblGustos,
            this.lblRetiro,
            this.lblPentrega,
            this.lblRanking});
            this.status.Location = new System.Drawing.Point(0, 597);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(987, 24);
            this.status.TabIndex = 33;
            this.status.Text = "statusStrip1";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.toolStripStatusLabel3.ForeColor = System.Drawing.Color.DarkRed;
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(101, 19);
            this.toolStripStatusLabel3.Text = "[Supr Borrar Item]";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.toolStripStatusLabel2.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(4, 19);
            // 
            // lblCC
            // 
            this.lblCC.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.lblCC.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCC.ForeColor = System.Drawing.Color.Black;
            this.lblCC.Name = "lblCC";
            this.lblCC.Size = new System.Drawing.Size(79, 19);
            this.lblCC.Text = "[F7-Efectivo]";
            // 
            // lblSeparador
            // 
            this.lblSeparador.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblSeparador.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.lblSeparador.Name = "lblSeparador";
            this.lblSeparador.Size = new System.Drawing.Size(4, 19);
            // 
            // lblMercadoPago
            // 
            this.lblMercadoPago.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblMercadoPago.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.lblMercadoPago.Name = "lblMercadoPago";
            this.lblMercadoPago.Size = new System.Drawing.Size(110, 19);
            this.lblMercadoPago.Text = "[F2-MercadoPago]";
            // 
            // lblCliente
            // 
            this.lblCliente.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblCliente.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(128, 19);
            this.lblCliente.Text = "[ F4-Ver Datos Cliente]";
            // 
            // lblGustos
            // 
            this.lblGustos.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.lblGustos.Name = "lblGustos";
            this.lblGustos.Size = new System.Drawing.Size(165, 19);
            this.lblGustos.Text = "[ F3-Editar Item Seleccionado]";
            // 
            // lblRetiro
            // 
            this.lblRetiro.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblRetiro.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.lblRetiro.Name = "lblRetiro";
            this.lblRetiro.Size = new System.Drawing.Size(76, 19);
            this.lblRetiro.Text = "[ F12-Retiro]";
            // 
            // lblPentrega
            // 
            this.lblPentrega.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right)));
            this.lblPentrega.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.lblPentrega.Name = "lblPentrega";
            this.lblPentrega.Size = new System.Drawing.Size(138, 19);
            this.lblPentrega.Text = "[ F9-Programar Entrega]";
            // 
            // lblRanking
            // 
            this.lblRanking.Image = global::VenetoDigital.UI.IconosSmall._1star;
            this.lblRanking.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblRanking.Name = "lblRanking";
            this.lblRanking.Size = new System.Drawing.Size(83, 19);
            this.lblRanking.Text = "F6-Ranking";
            this.lblRanking.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProducto
            // 
            this.lblProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProducto.ForeColor = System.Drawing.Color.Black;
            this.lblProducto.Location = new System.Drawing.Point(177, 183);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Size = new System.Drawing.Size(423, 36);
            this.lblProducto.TabIndex = 36;
            this.lblProducto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gbGustos
            // 
            this.gbGustos.Controls.Add(this.dtgGustos);
            this.gbGustos.Location = new System.Drawing.Point(655, 224);
            this.gbGustos.Name = "gbGustos";
            this.gbGustos.Size = new System.Drawing.Size(308, 308);
            this.gbGustos.TabIndex = 40;
            this.gbGustos.TabStop = false;
            this.gbGustos.Text = "Gustos";
            // 
            // obsevacionesTextBox
            // 
            this.obsevacionesTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.obsevacionesTextBox.Location = new System.Drawing.Point(106, 538);
            this.obsevacionesTextBox.MaxLength = 500;
            this.obsevacionesTextBox.Multiline = true;
            this.obsevacionesTextBox.Name = "obsevacionesTextBox";
            this.obsevacionesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.obsevacionesTextBox.Size = new System.Drawing.Size(543, 43);
            this.obsevacionesTextBox.TabIndex = 3;
            this.obsevacionesTextBox.Enter += new System.EventHandler(this.obsevacionesTextBox_Enter);
            this.obsevacionesTextBox.Leave += new System.EventHandler(this.obsevacionesTextBox_Leave);
            // 
            // btnPromociones
            // 
            this.btnPromociones.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPromociones.Location = new System.Drawing.Point(825, 183);
            this.btnPromociones.Name = "btnPromociones";
            this.btnPromociones.Size = new System.Drawing.Size(98, 34);
            this.btnPromociones.TabIndex = 42;
            this.btnPromociones.TabStop = false;
            this.btnPromociones.Text = "Promociones (F11)";
            this.btnPromociones.UseVisualStyleBackColor = true;
            this.btnPromociones.Click += new System.EventHandler(this.btnPromociones_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblPrecioTotal);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(693, 102);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(270, 72);
            this.groupBox1.TabIndex = 44;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Total:";
            // 
            // lblPrecioTotal
            // 
            this.lblPrecioTotal.BackColor = System.Drawing.SystemColors.ControlDark;
            this.lblPrecioTotal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblPrecioTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioTotal.ForeColor = System.Drawing.Color.DarkRed;
            this.lblPrecioTotal.Location = new System.Drawing.Point(6, 19);
            this.lblPrecioTotal.MaximumSize = new System.Drawing.Size(218, 31);
            this.lblPrecioTotal.Name = "lblPrecioTotal";
            this.lblPrecioTotal.ReadOnly = true;
            this.lblPrecioTotal.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.lblPrecioTotal.Size = new System.Drawing.Size(218, 31);
            this.lblPrecioTotal.TabIndex = 0;
            this.lblPrecioTotal.TabStop = false;
            this.lblPrecioTotal.Text = "1000000";
            // 
            // btnPagoTarjeta
            // 
            this.btnPagoTarjeta.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPagoTarjeta.Location = new System.Drawing.Point(721, 183);
            this.btnPagoTarjeta.Name = "btnPagoTarjeta";
            this.btnPagoTarjeta.Size = new System.Drawing.Size(98, 34);
            this.btnPagoTarjeta.TabIndex = 46;
            this.btnPagoTarjeta.TabStop = false;
            this.btnPagoTarjeta.Text = "Pago con Tarjeta (F10)";
            this.btnPagoTarjeta.UseVisualStyleBackColor = true;
            this.btnPagoTarjeta.Click += new System.EventHandler(this.btnPagoTarjeta_Click);
            // 
            // gbDatosCliente
            // 
            this.gbDatosCliente.Controls.Add(this.lblDatosPedidoCliente);
            this.gbDatosCliente.Location = new System.Drawing.Point(123, 4);
            this.gbDatosCliente.Name = "gbDatosCliente";
            this.gbDatosCliente.Size = new System.Drawing.Size(477, 62);
            this.gbDatosCliente.TabIndex = 48;
            this.gbDatosCliente.TabStop = false;
            this.gbDatosCliente.Text = "Cliente";
            // 
            // lblDatosPedidoCliente
            // 
            this.lblDatosPedidoCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDatosPedidoCliente.Location = new System.Drawing.Point(6, 12);
            this.lblDatosPedidoCliente.Name = "lblDatosPedidoCliente";
            this.lblDatosPedidoCliente.Size = new System.Drawing.Size(465, 47);
            this.lblDatosPedidoCliente.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblEstadoPedido);
            this.groupBox3.Location = new System.Drawing.Point(606, 4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(204, 45);
            this.groupBox3.TabIndex = 49;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Estado Pedido";
            // 
            // lblEstadoPedido
            // 
            this.lblEstadoPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoPedido.Location = new System.Drawing.Point(11, 12);
            this.lblEstadoPedido.Name = "lblEstadoPedido";
            this.lblEstadoPedido.Size = new System.Drawing.Size(187, 30);
            this.lblEstadoPedido.TabIndex = 0;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txtMPEfectivo);
            this.groupBox4.Controls.Add(this.lblMPEfectivo);
            this.groupBox4.Controls.Add(this.lblFormadePago);
            this.groupBox4.Location = new System.Drawing.Point(815, 4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(148, 92);
            this.groupBox4.TabIndex = 50;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Forma de Pago";
            // 
            // lblFormadePago
            // 
            this.lblFormadePago.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormadePago.Location = new System.Drawing.Point(6, 16);
            this.lblFormadePago.Name = "lblFormadePago";
            this.lblFormadePago.Size = new System.Drawing.Size(136, 21);
            this.lblFormadePago.TabIndex = 0;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.lblImagenAdvertencia);
            this.groupBox5.Controls.Add(this.lblStock);
            this.groupBox5.Location = new System.Drawing.Point(16, 175);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(136, 44);
            this.groupBox5.TabIndex = 52;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Stock";
            // 
            // lblImagenAdvertencia
            // 
            this.lblImagenAdvertencia.Image = global::VenetoDigital.UI.Iconos.alert16x16;
            this.lblImagenAdvertencia.Location = new System.Drawing.Point(6, 16);
            this.lblImagenAdvertencia.Name = "lblImagenAdvertencia";
            this.lblImagenAdvertencia.Size = new System.Drawing.Size(20, 18);
            this.lblImagenAdvertencia.TabIndex = 53;
            this.lblImagenAdvertencia.Visible = false;
            // 
            // lblStock
            // 
            this.lblStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStock.Location = new System.Drawing.Point(32, 17);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(98, 17);
            this.lblStock.TabIndex = 54;
            this.lblStock.Text = "0";
            this.lblStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Image = global::VenetoDigital.UI.Properties.Resources.aceptar;
            this.btnAgregar.Location = new System.Drawing.Point(606, 110);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(81, 61);
            this.btnAgregar.TabIndex = 4;
            this.btnAgregar.TabStop = false;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            this.btnAgregar.Enter += new System.EventHandler(this.btnAgregar_Enter);
            this.btnAgregar.Leave += new System.EventHandler(this.btnAgregar_Leave);
            // 
            // pbDetalle
            // 
            this.pbDetalle.Image = global::VenetoDigital.UI.Iconos.detail16x16_red;
            this.pbDetalle.InitialImage = global::VenetoDigital.UI.Iconos.detail16x16;
            this.pbDetalle.Location = new System.Drawing.Point(158, 183);
            this.pbDetalle.Name = "pbDetalle";
            this.pbDetalle.Size = new System.Drawing.Size(16, 16);
            this.pbDetalle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pbDetalle.TabIndex = 61;
            this.pbDetalle.TabStop = false;
            this.pbDetalle.Visible = false;
            this.pbDetalle.MouseHover += new System.EventHandler(this.pbDetalle_MouseHover);
            // 
            // ttDetalle
            // 
            this.ttDetalle.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.ttDetalle.ToolTipTitle = "Detalle Producto";
            // 
            // bgwImprimirComanda
            // 
            this.bgwImprimirComanda.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgwImprimirComanda_DoWork);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::VenetoDigital.UI.Iconos.system;
            this.pictureBox1.Location = new System.Drawing.Point(0, 39);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(35, 30);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 63;
            this.pictureBox1.TabStop = false;
            // 
            // cmbSistemas
            // 
            this.cmbSistemas.DisplayMember = "Nombre";
            this.cmbSistemas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSistemas.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSistemas.FormattingEnabled = true;
            this.cmbSistemas.Location = new System.Drawing.Point(37, 44);
            this.cmbSistemas.Name = "cmbSistemas";
            this.cmbSistemas.Size = new System.Drawing.Size(80, 20);
            this.cmbSistemas.TabIndex = 64;
            this.cmbSistemas.TabStop = false;
            this.cmbSistemas.ValueMember = "Id";
            this.cmbSistemas.SelectedValueChanged += new System.EventHandler(this.cmbSistemas_SelectedValueChanged);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::VenetoDigital.UI.Iconos.VerPrecios;
            this.pictureBox2.Location = new System.Drawing.Point(0, 11);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(35, 30);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 65;
            this.pictureBox2.TabStop = false;
            // 
            // lblMPEfectivo
            // 
            this.lblMPEfectivo.AutoSize = true;
            this.lblMPEfectivo.Location = new System.Drawing.Point(17, 41);
            this.lblMPEfectivo.Name = "lblMPEfectivo";
            this.lblMPEfectivo.Size = new System.Drawing.Size(49, 13);
            this.lblMPEfectivo.TabIndex = 2;
            this.lblMPEfectivo.Text = "Efectivo:";
            this.lblMPEfectivo.Visible = false;
            // 
            // txtPrecio
            // 
            this.txtPrecio.BackColor = System.Drawing.Color.White;
            this.txtPrecio.Enabled = false;
            this.txtPrecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtPrecio.ForeColor = System.Drawing.Color.Black;
            this.txtPrecio.Location = new System.Drawing.Point(184, 137);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(55, 26);
            this.txtPrecio.TabIndex = 62;
            this.txtPrecio.TabStop = false;
            this.txtPrecio.Enter += new System.EventHandler(this.txtPrecio_Enter);
            this.txtPrecio.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPrecio_KeyDown);
            this.txtPrecio.Leave += new System.EventHandler(this.txtPrecio_Leave);
            // 
            // cmbLista
            // 
            this.cmbLista.DisplayMember = "Text";
            this.cmbLista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLista.FormattingEnabled = true;
            this.cmbLista.Location = new System.Drawing.Point(37, 16);
            this.cmbLista.Name = "cmbLista";
            this.cmbLista.Size = new System.Drawing.Size(80, 21);
            this.cmbLista.TabIndex = 47;
            this.cmbLista.TabStop = false;
            this.cmbLista.ValueMember = "Value";
            // 
            // dtgGustos
            // 
            this.dtgGustos.AllowUserToAddRows = false;
            this.dtgGustos.AllowUserToDeleteRows = false;
            this.dtgGustos.AllowUserToResizeRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dtgGustos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dtgGustos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dtgGustos.BackgroundColor = System.Drawing.Color.White;
            this.dtgGustos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgGustos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.NombreGusto});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgGustos.DefaultCellStyle = dataGridViewCellStyle4;
            this.dtgGustos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgGustos.Location = new System.Drawing.Point(3, 16);
            this.dtgGustos.MultiSelect = false;
            this.dtgGustos.Name = "dtgGustos";
            this.dtgGustos.ReadOnly = true;
            this.dtgGustos.RowHeadersVisible = false;
            this.dtgGustos.RowTemplate.Height = 20;
            this.dtgGustos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgGustos.Size = new System.Drawing.Size(302, 289);
            this.dtgGustos.StandardTab = true;
            this.dtgGustos.TabIndex = 56;
            this.dtgGustos.TabStop = false;
            // 
            // NombreGusto
            // 
            this.NombreGusto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NombreGusto.DataPropertyName = "Nombre";
            this.NombreGusto.HeaderText = "Nombre";
            this.NombreGusto.Name = "NombreGusto";
            this.NombreGusto.ReadOnly = true;
            // 
            // txtCantidad
            // 
            this.txtCantidad.BackColor = System.Drawing.Color.White;
            this.txtCantidad.Enabled = false;
            this.txtCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCantidad.ForeColor = System.Drawing.Color.Black;
            this.txtCantidad.Location = new System.Drawing.Point(125, 137);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(51, 26);
            this.txtCantidad.TabIndex = 1;
            this.txtCantidad.TabStop = false;
            this.txtCantidad.Enter += new System.EventHandler(this.txtCantidad_Enter);
            this.txtCantidad.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCantidad_KeyDown);
            this.txtCantidad.Leave += new System.EventHandler(this.txtCantidad_Leave);
            // 
            // itemPedidoGrillaStandard
            // 
            this.itemPedidoGrillaStandard.AllowUserToAddRows = false;
            this.itemPedidoGrillaStandard.AllowUserToDeleteRows = false;
            this.itemPedidoGrillaStandard.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.itemPedidoGrillaStandard.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.itemPedidoGrillaStandard.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.itemPedidoGrillaStandard.BackgroundColor = System.Drawing.Color.White;
            this.itemPedidoGrillaStandard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.itemPedidoGrillaStandard.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn3,
            this.PrecioModificado,
            this.PrecioUnitario,
            this.SubTotal,
            this.ObservacionItem});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.itemPedidoGrillaStandard.DefaultCellStyle = dataGridViewCellStyle2;
            this.itemPedidoGrillaStandard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.itemPedidoGrillaStandard.Location = new System.Drawing.Point(3, 16);
            this.itemPedidoGrillaStandard.MultiSelect = false;
            this.itemPedidoGrillaStandard.Name = "itemPedidoGrillaStandard";
            this.itemPedidoGrillaStandard.ReadOnly = true;
            this.itemPedidoGrillaStandard.RowHeadersVisible = false;
            this.itemPedidoGrillaStandard.RowTemplate.Height = 20;
            this.itemPedidoGrillaStandard.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.itemPedidoGrillaStandard.Size = new System.Drawing.Size(634, 292);
            this.itemPedidoGrillaStandard.StandardTab = true;
            this.itemPedidoGrillaStandard.TabIndex = 2;
            this.itemPedidoGrillaStandard.DataSourceChanged += new System.EventHandler(this.itemPedidoGrillaStandard_DataSourceChanged);
            this.itemPedidoGrillaStandard.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.itemPedidoGrillaStandard_CellClick);
            this.itemPedidoGrillaStandard.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.itemPedidoGrillaStandard_DataBindingComplete);
            this.itemPedidoGrillaStandard.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.itemPedidoGrillaStandard_RowEnter);
            this.itemPedidoGrillaStandard.RowLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.itemPedidoGrillaStandard_RowLeave);
            this.itemPedidoGrillaStandard.KeyDown += new System.Windows.Forms.KeyEventHandler(this.itemPedidoGrillaStandard_KeyDown);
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
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Producto";
            this.dataGridViewTextBoxColumn5.HeaderText = "Producto/Promocion";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn5.Width = 111;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Cantidad";
            this.dataGridViewTextBoxColumn3.HeaderText = "Cant.";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 25;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn3.Width = 38;
            // 
            // PrecioModificado
            // 
            this.PrecioModificado.DataPropertyName = "PrecioModificado";
            this.PrecioModificado.HeaderText = "PrecioModificado";
            this.PrecioModificado.Name = "PrecioModificado";
            this.PrecioModificado.ReadOnly = true;
            this.PrecioModificado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PrecioModificado.Visible = false;
            this.PrecioModificado.Width = 95;
            // 
            // PrecioUnitario
            // 
            this.PrecioUnitario.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.PrecioUnitario.DataPropertyName = "PrecioUnitario";
            this.PrecioUnitario.HeaderText = "Unitario";
            this.PrecioUnitario.Name = "PrecioUnitario";
            this.PrecioUnitario.ReadOnly = true;
            this.PrecioUnitario.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PrecioUnitario.Width = 49;
            // 
            // SubTotal
            // 
            this.SubTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.SubTotal.DataPropertyName = "SubTotal";
            this.SubTotal.HeaderText = "SubTotal";
            this.SubTotal.Name = "SubTotal";
            this.SubTotal.ReadOnly = true;
            this.SubTotal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.SubTotal.Width = 56;
            // 
            // ObservacionItem
            // 
            this.ObservacionItem.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ObservacionItem.DataPropertyName = "Observacion";
            this.ObservacionItem.HeaderText = "Observacion Item";
            this.ObservacionItem.Name = "ObservacionItem";
            this.ObservacionItem.ReadOnly = true;
            this.ObservacionItem.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // txtMPEfectivo
            // 
            this.txtMPEfectivo.Location = new System.Drawing.Point(18, 57);
            this.txtMPEfectivo.Name = "txtMPEfectivo";
            this.txtMPEfectivo.Size = new System.Drawing.Size(112, 20);
            this.txtMPEfectivo.TabIndex = 3;
            this.txtMPEfectivo.Visible = false;
            // 
            // frmNuevoPedido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(987, 621);
            this.ControlBox = false;
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.cmbSistemas);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.pbDetalle);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(label4);
            this.Controls.Add(this.txtObservacionItemPedido);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.gbDatosCliente);
            this.Controls.Add(this.cmbLista);
            this.Controls.Add(this.btnPagoTarjeta);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnPromociones);
            this.Controls.Add(obsevacionesLabel);
            this.Controls.Add(this.obsevacionesTextBox);
            this.Controls.Add(this.gbGustos);
            this.Controls.Add(this.status);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(label3);
            this.Controls.Add(label2);
            this.Controls.Add(label1);
            this.Controls.Add(this.txtCodProducto);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.gbItems);
            this.Controls.Add(this.btnBuscarProductos);
            this.Controls.Add(this.lblProducto);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "frmNuevoPedido";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nuevo Pedido";
            this.Load += new System.EventHandler(this.frmNuevoPedido_Load);
            this.Shown += new System.EventHandler(this.frmNuevoPedido_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmNuevoPedido_KeyDown);
            this.gbItems.ResumeLayout(false);
            this.status.ResumeLayout(false);
            this.status.PerformLayout();
            this.gbGustos.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gbDatosCliente.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbDetalle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgGustos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemPedidoGrillaStandard)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBuscarProductos;
        private System.Windows.Forms.GroupBox gbItems;
        private ControlesVD.GrillaStandard itemPedidoGrillaStandard;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.TextBox txtCodProducto;
        private System.Windows.Forms.TextBox txtObservacionItemPedido;
        private ControlesVD.TextBoxStandardOnlyNumbers txtCantidad;
        private System.Windows.Forms.StatusStrip status;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.GroupBox gbGustos;
        private ControlesVD.GrillaStandard dtgGustos;
        private System.Windows.Forms.TextBox obsevacionesTextBox;
        private System.Windows.Forms.Button btnPromociones;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnPagoTarjeta;
        private System.Windows.Forms.ToolStripStatusLabel lblSeparador;
        private System.Windows.Forms.ToolStripStatusLabel lblCC;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel lblCliente;
        private ControlesVD.ComboBoxListaPrecios cmbLista;
        private System.Windows.Forms.GroupBox gbDatosCliente;
        private System.Windows.Forms.Label lblDatosPedidoCliente;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblEstadoPedido;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label lblFormadePago;
        private System.Windows.Forms.DataGridViewTextBoxColumn NombreGusto;
        private System.Windows.Forms.ToolStripStatusLabel lblGustos;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblImagenAdvertencia;
        private System.Windows.Forms.ToolStripStatusLabel lblPentrega;
        private System.Windows.Forms.ToolStripStatusLabel lblRetiro;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.PictureBox pbDetalle;
        private System.Windows.Forms.ToolTip ttDetalle;
        private System.ComponentModel.BackgroundWorker bgwImprimirComanda;
        private ControlesVD.TextBoxStandardDecimals txtPrecio;
        private System.Windows.Forms.ToolStripStatusLabel lblRanking;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox cmbSistemas;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioModificado;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioUnitario;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn ObservacionItem;
        private System.Windows.Forms.TextBox lblPrecioTotal;
        private System.Windows.Forms.ToolStripStatusLabel lblMercadoPago;
        private System.Windows.Forms.Label lblMPEfectivo;
        private ControlesVD.TextBoxStandardDecimals txtMPEfectivo;
    }
}