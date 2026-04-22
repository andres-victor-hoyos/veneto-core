namespace VenetoDigital.UI.Productos
{
    partial class frmDetalleProductos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDetalleProductos));
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txtAbreviaturaFiscal = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.label19 = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.RichTextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.txtCodFabrica = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.label17 = new System.Windows.Forms.Label();
            this.lblTentativos = new System.Windows.Forms.Label();
            this.lstCodigosTentativos = new System.Windows.Forms.ListBox();
            this.txtCodigoDeBarras = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbFamilia = new System.Windows.Forms.ComboBox();
            this.cmbSubFamilia = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCodigo = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.txtNombre = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDescuentoMostrador = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.txtPrecioDelivery = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.txtPrecioMostrador = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.gbDepositos = new System.Windows.Forms.GroupBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtAbiertos = new VenetoDigital.UI.ControlesVD.TextBoxStandardOnlyNumbers();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ndCantidad = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.btnDeseleccionar = new System.Windows.Forms.Button();
            this.btnDescontar = new System.Windows.Forms.Button();
            this.lblProductoDependiente = new System.Windows.Forms.Label();
            this.gbPeso = new System.Windows.Forms.GroupBox();
            this.txtPeso = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.label13 = new System.Windows.Forms.Label();
            this.gbStock = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtMaximo = new VenetoDigital.UI.ControlesVD.TextBoxStandardOnlyNumbers();
            this.txtStockTotal = new VenetoDigital.UI.ControlesVD.TextBoxStandardOnlyNumbers();
            this.txtMinimo = new VenetoDigital.UI.ControlesVD.TextBoxStandardOnlyNumbers();
            this.tbpIngredientes = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dtgIngredientes = new System.Windows.Forms.DataGridView();
            this._IdProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.btnAgregarIngrediente = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnBorrarIngrediente = new System.Windows.Forms.ToolStripButton();
            this.tbpGustosSel = new System.Windows.Forms.TabPage();
            this.txtCantidadGustosSeleccionables = new VenetoDigital.UI.ControlesVD.TextBoxStandardOnlyNumbers();
            this.label14 = new System.Windows.Forms.Label();
            this.gbGustosSeleccionables = new System.Windows.Forms.GroupBox();
            this.dtgGustoSeleccionables = new System.Windows.Forms.DataGridView();
            this._IdProductoGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnAgregarGustos = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnQuitarGusto = new System.Windows.Forms.ToolStripButton();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttMensaje = new System.Windows.Forms.ToolTip(this.components);
            this.tabControl.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.gbDepositos.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ndCantidad)).BeginInit();
            this.gbPeso.SuspendLayout();
            this.gbStock.SuspendLayout();
            this.tbpIngredientes.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgIngredientes)).BeginInit();
            this.toolStrip2.SuspendLayout();
            this.tbpGustosSel.SuspendLayout();
            this.gbGustosSeleccionables.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgGustoSeleccionables)).BeginInit();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPage1);
            this.tabControl.Controls.Add(this.tabPage2);
            this.tabControl.Controls.Add(this.tabPage3);
            this.tabControl.Controls.Add(this.tbpIngredientes);
            this.tabControl.Controls.Add(this.tbpGustosSel);
            this.tabControl.Location = new System.Drawing.Point(12, 12);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(497, 312);
            this.tabControl.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.SystemColors.Control;
            this.tabPage1.Controls.Add(this.txtAbreviaturaFiscal);
            this.tabPage1.Controls.Add(this.label19);
            this.tabPage1.Controls.Add(this.txtDescripcion);
            this.tabPage1.Controls.Add(this.label18);
            this.tabPage1.Controls.Add(this.txtCodFabrica);
            this.tabPage1.Controls.Add(this.label17);
            this.tabPage1.Controls.Add(this.lblTentativos);
            this.tabPage1.Controls.Add(this.lstCodigosTentativos);
            this.tabPage1.Controls.Add(this.txtCodigoDeBarras);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.cmbFamilia);
            this.tabPage1.Controls.Add(this.cmbSubFamilia);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.txtCodigo);
            this.tabPage1.Controls.Add(this.txtNombre);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(489, 286);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Datos Generales";
            // 
            // txtAbreviaturaFiscal
            // 
            this.txtAbreviaturaFiscal.BackColor = System.Drawing.SystemColors.Window;
            this.txtAbreviaturaFiscal.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAbreviaturaFiscal.Location = new System.Drawing.Point(97, 254);
            this.txtAbreviaturaFiscal.MaxLength = 20;
            this.txtAbreviaturaFiscal.Name = "txtAbreviaturaFiscal";
            this.txtAbreviaturaFiscal.Size = new System.Drawing.Size(208, 20);
            this.txtAbreviaturaFiscal.TabIndex = 36;
            this.ttMensaje.SetToolTip(this.txtAbreviaturaFiscal, "Si este campo no contiene texto, se mostrara el nombre en la impresión fiscal.");
            this.txtAbreviaturaFiscal.MouseHover += new System.EventHandler(this.txtAbreviaturaFiscal_MouseHover);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(5, 258);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(94, 13);
            this.label19.TabIndex = 37;
            this.label19.Text = "Abreviatura Fiscal:";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Location = new System.Drawing.Point(97, 180);
            this.txtDescripcion.MaxLength = 200;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(208, 66);
            this.txtDescripcion.TabIndex = 5;
            this.txtDescripcion.Text = "";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(29, 195);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(66, 13);
            this.label18.TabIndex = 35;
            this.label18.Text = "Descripcion:";
            // 
            // txtCodFabrica
            // 
            this.txtCodFabrica.BackColor = System.Drawing.SystemColors.Window;
            this.txtCodFabrica.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCodFabrica.Location = new System.Drawing.Point(97, 70);
            this.txtCodFabrica.Name = "txtCodFabrica";
            this.txtCodFabrica.Size = new System.Drawing.Size(208, 20);
            this.txtCodFabrica.TabIndex = 32;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(2, 73);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(93, 13);
            this.label17.TabIndex = 33;
            this.label17.Text = "Codigo de Fabrica";
            // 
            // lblTentativos
            // 
            this.lblTentativos.Location = new System.Drawing.Point(345, 27);
            this.lblTentativos.Name = "lblTentativos";
            this.lblTentativos.Size = new System.Drawing.Size(98, 13);
            this.lblTentativos.TabIndex = 31;
            this.lblTentativos.Text = "Códigos Tentativos";
            this.lblTentativos.Visible = false;
            // 
            // lstCodigosTentativos
            // 
            this.lstCodigosTentativos.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.lstCodigosTentativos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstCodigosTentativos.FormattingEnabled = true;
            this.lstCodigosTentativos.Location = new System.Drawing.Point(353, 44);
            this.lstCodigosTentativos.Name = "lstCodigosTentativos";
            this.lstCodigosTentativos.Size = new System.Drawing.Size(82, 234);
            this.lstCodigosTentativos.TabIndex = 30;
            this.lstCodigosTentativos.TabStop = false;
            this.lstCodigosTentativos.Visible = false;
            this.lstCodigosTentativos.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lstCodigosTentativos_MouseClick);
            // 
            // txtCodigoDeBarras
            // 
            this.txtCodigoDeBarras.BackColor = System.Drawing.SystemColors.Window;
            this.txtCodigoDeBarras.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCodigoDeBarras.Location = new System.Drawing.Point(97, 98);
            this.txtCodigoDeBarras.Name = "txtCodigoDeBarras";
            this.txtCodigoDeBarras.Size = new System.Drawing.Size(208, 20);
            this.txtCodigoDeBarras.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Codigo de Barras";
            // 
            // cmbFamilia
            // 
            this.cmbFamilia.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFamilia.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFamilia.BackColor = System.Drawing.SystemColors.Window;
            this.cmbFamilia.DisplayMember = "Nombre";
            this.cmbFamilia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFamilia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbFamilia.FormattingEnabled = true;
            this.cmbFamilia.Location = new System.Drawing.Point(97, 124);
            this.cmbFamilia.Name = "cmbFamilia";
            this.cmbFamilia.Size = new System.Drawing.Size(208, 21);
            this.cmbFamilia.TabIndex = 3;
            this.cmbFamilia.ValueMember = "Id";
            this.cmbFamilia.SelectionChangeCommitted += new System.EventHandler(this.cmbFamilia_SelectionChangeCommitted);
            // 
            // cmbSubFamilia
            // 
            this.cmbSubFamilia.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSubFamilia.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSubFamilia.BackColor = System.Drawing.SystemColors.Window;
            this.cmbSubFamilia.DisplayMember = "Nombre";
            this.cmbSubFamilia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubFamilia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbSubFamilia.FormattingEnabled = true;
            this.cmbSubFamilia.Location = new System.Drawing.Point(97, 152);
            this.cmbSubFamilia.Name = "cmbSubFamilia";
            this.cmbSubFamilia.Size = new System.Drawing.Size(208, 21);
            this.cmbSubFamilia.TabIndex = 4;
            this.cmbSubFamilia.ValueMember = "Id";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(53, 128);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Familia:";
            // 
            // txtCodigo
            // 
            this.txtCodigo.BackColor = System.Drawing.SystemColors.Window;
            this.txtCodigo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCodigo.Location = new System.Drawing.Point(97, 44);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(208, 20);
            this.txtCodigo.TabIndex = 1;
            this.txtCodigo.Leave += new System.EventHandler(this.txtCodigo_Leave);
            // 
            // txtNombre
            // 
            this.txtNombre.BackColor = System.Drawing.SystemColors.Window;
            this.txtNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNombre.Location = new System.Drawing.Point(97, 19);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(208, 20);
            this.txtNombre.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(34, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "SubFamilia:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(55, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Codigo";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(51, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.SystemColors.Control;
            this.tabPage2.Controls.Add(this.label16);
            this.tabPage2.Controls.Add(this.label15);
            this.tabPage2.Controls.Add(this.label9);
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.txtDescuentoMostrador);
            this.tabPage2.Controls.Add(this.txtPrecioDelivery);
            this.tabPage2.Controls.Add(this.txtPrecioMostrador);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(489, 286);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Precios";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(399, 18);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(19, 15);
            this.label16.TabIndex = 17;
            this.label16.Text = "%";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(196, 19);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(144, 13);
            this.label15.TabIndex = 15;
            this.label15.Text = "Descuento venta mostrador :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(30, 53);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(48, 13);
            this.label9.TabIndex = 5;
            this.label9.Text = "Delivery:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(21, 19);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(57, 13);
            this.label8.TabIndex = 4;
            this.label8.Text = "Mostrador:";
            // 
            // txtDescuentoMostrador
            // 
            this.txtDescuentoMostrador.Location = new System.Drawing.Point(343, 15);
            this.txtDescuentoMostrador.Name = "txtDescuentoMostrador";
            this.txtDescuentoMostrador.Size = new System.Drawing.Size(50, 20);
            this.txtDescuentoMostrador.TabIndex = 16;
            // 
            // txtPrecioDelivery
            // 
            this.txtPrecioDelivery.Location = new System.Drawing.Point(80, 49);
            this.txtPrecioDelivery.Name = "txtPrecioDelivery";
            this.txtPrecioDelivery.Size = new System.Drawing.Size(100, 20);
            this.txtPrecioDelivery.TabIndex = 1;
            // 
            // txtPrecioMostrador
            // 
            this.txtPrecioMostrador.Location = new System.Drawing.Point(80, 15);
            this.txtPrecioMostrador.Name = "txtPrecioMostrador";
            this.txtPrecioMostrador.Size = new System.Drawing.Size(100, 20);
            this.txtPrecioMostrador.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.SystemColors.Control;
            this.tabPage3.Controls.Add(this.gbDepositos);
            this.tabPage3.Controls.Add(this.groupBox2);
            this.tabPage3.Controls.Add(this.gbPeso);
            this.tabPage3.Controls.Add(this.gbStock);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(489, 286);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Stock";
            // 
            // gbDepositos
            // 
            this.gbDepositos.Controls.Add(this.label20);
            this.gbDepositos.Controls.Add(this.txtAbiertos);
            this.gbDepositos.Location = new System.Drawing.Point(9, 142);
            this.gbDepositos.Name = "gbDepositos";
            this.gbDepositos.Size = new System.Drawing.Size(200, 79);
            this.gbDepositos.TabIndex = 16;
            this.gbDepositos.TabStop = false;
            this.gbDepositos.Text = "Depósitos";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(6, 30);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(83, 13);
            this.label20.TabIndex = 9;
            this.label20.Text = "Baldes Abiertos:";
            // 
            // txtAbiertos
            // 
            this.txtAbiertos.Location = new System.Drawing.Point(95, 26);
            this.txtAbiertos.MaxLength = 2;
            this.txtAbiertos.Name = "txtAbiertos";
            this.txtAbiertos.Size = new System.Drawing.Size(53, 20);
            this.txtAbiertos.TabIndex = 8;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ndCantidad);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.btnDeseleccionar);
            this.groupBox2.Controls.Add(this.btnDescontar);
            this.groupBox2.Controls.Add(this.lblProductoDependiente);
            this.groupBox2.Location = new System.Drawing.Point(215, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(268, 274);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Producto Ficticio:";
            // 
            // ndCantidad
            // 
            this.ndCantidad.Enabled = false;
            this.ndCantidad.Location = new System.Drawing.Point(18, 146);
            this.ndCantidad.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.ndCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.ndCantidad.Name = "ndCantidad";
            this.ndCantidad.Size = new System.Drawing.Size(105, 20);
            this.ndCantidad.TabIndex = 12;
            this.ndCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 129);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Cantidad a descontar:";
            // 
            // btnDeseleccionar
            // 
            this.btnDeseleccionar.Location = new System.Drawing.Point(168, 157);
            this.btnDeseleccionar.Name = "btnDeseleccionar";
            this.btnDeseleccionar.Size = new System.Drawing.Size(94, 31);
            this.btnDeseleccionar.TabIndex = 9;
            this.btnDeseleccionar.Text = "Deseleccionar...";
            this.btnDeseleccionar.UseVisualStyleBackColor = true;
            this.btnDeseleccionar.Click += new System.EventHandler(this.btnDeseleccionar_Click);
            // 
            // btnDescontar
            // 
            this.btnDescontar.Location = new System.Drawing.Point(18, 84);
            this.btnDescontar.Name = "btnDescontar";
            this.btnDescontar.Size = new System.Drawing.Size(140, 32);
            this.btnDescontar.TabIndex = 8;
            this.btnDescontar.Text = "Seleccionar Producto...";
            this.btnDescontar.UseVisualStyleBackColor = true;
            this.btnDescontar.Click += new System.EventHandler(this.btnDescontar_Click);
            // 
            // lblProductoDependiente
            // 
            this.lblProductoDependiente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductoDependiente.Location = new System.Drawing.Point(14, 25);
            this.lblProductoDependiente.Name = "lblProductoDependiente";
            this.lblProductoDependiente.Size = new System.Drawing.Size(254, 52);
            this.lblProductoDependiente.TabIndex = 7;
            this.lblProductoDependiente.Text = "Sin Producto";
            // 
            // gbPeso
            // 
            this.gbPeso.Controls.Add(this.txtPeso);
            this.gbPeso.Controls.Add(this.label13);
            this.gbPeso.Location = new System.Drawing.Point(9, 227);
            this.gbPeso.Name = "gbPeso";
            this.gbPeso.Size = new System.Drawing.Size(203, 53);
            this.gbPeso.TabIndex = 14;
            this.gbPeso.TabStop = false;
            this.gbPeso.Text = "Peso - Kilos";
            // 
            // txtPeso
            // 
            this.txtPeso.Location = new System.Drawing.Point(74, 19);
            this.txtPeso.Name = "txtPeso";
            this.txtPeso.Size = new System.Drawing.Size(100, 20);
            this.txtPeso.TabIndex = 14;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(40, 23);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(28, 13);
            this.label13.TabIndex = 13;
            this.label13.Text = "Kgs:";
            // 
            // gbStock
            // 
            this.gbStock.Controls.Add(this.label11);
            this.gbStock.Controls.Add(this.label10);
            this.gbStock.Controls.Add(this.label12);
            this.gbStock.Controls.Add(this.txtMaximo);
            this.gbStock.Controls.Add(this.txtStockTotal);
            this.gbStock.Controls.Add(this.txtMinimo);
            this.gbStock.Location = new System.Drawing.Point(9, 6);
            this.gbStock.Name = "gbStock";
            this.gbStock.Size = new System.Drawing.Size(200, 130);
            this.gbStock.TabIndex = 3;
            this.gbStock.TabStop = false;
            this.gbStock.Text = "Control de Stock";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(28, 94);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(46, 13);
            this.label11.TabIndex = 4;
            this.label11.Text = "Máximo:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(28, 64);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(45, 13);
            this.label10.TabIndex = 3;
            this.label10.Text = "Mínimo:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(8, 32);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(65, 13);
            this.label12.TabIndex = 5;
            this.label12.Text = "Stock Total:";
            // 
            // txtMaximo
            // 
            this.txtMaximo.Location = new System.Drawing.Point(74, 90);
            this.txtMaximo.Name = "txtMaximo";
            this.txtMaximo.Size = new System.Drawing.Size(100, 20);
            this.txtMaximo.TabIndex = 2;
            // 
            // txtStockTotal
            // 
            this.txtStockTotal.Location = new System.Drawing.Point(74, 28);
            this.txtStockTotal.Name = "txtStockTotal";
            this.txtStockTotal.Size = new System.Drawing.Size(100, 20);
            this.txtStockTotal.TabIndex = 0;
            // 
            // txtMinimo
            // 
            this.txtMinimo.Location = new System.Drawing.Point(74, 60);
            this.txtMinimo.Name = "txtMinimo";
            this.txtMinimo.Size = new System.Drawing.Size(100, 20);
            this.txtMinimo.TabIndex = 1;
            // 
            // tbpIngredientes
            // 
            this.tbpIngredientes.BackColor = System.Drawing.SystemColors.Control;
            this.tbpIngredientes.Controls.Add(this.groupBox3);
            this.tbpIngredientes.Location = new System.Drawing.Point(4, 22);
            this.tbpIngredientes.Name = "tbpIngredientes";
            this.tbpIngredientes.Padding = new System.Windows.Forms.Padding(3);
            this.tbpIngredientes.Size = new System.Drawing.Size(489, 286);
            this.tbpIngredientes.TabIndex = 3;
            this.tbpIngredientes.Text = "Ingredientes";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.dtgIngredientes);
            this.groupBox3.Controls.Add(this.toolStrip2);
            this.groupBox3.Location = new System.Drawing.Point(6, 6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(477, 274);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Composición del Producto:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(207, 249);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(259, 13);
            this.label7.TabIndex = 3;
            this.label7.Text = "Edite la cantidad a descontar directamente en la grilla";
            // 
            // dtgIngredientes
            // 
            this.dtgIngredientes.AllowUserToAddRows = false;
            this.dtgIngredientes.AllowUserToDeleteRows = false;
            this.dtgIngredientes.AllowUserToResizeColumns = false;
            this.dtgIngredientes.AllowUserToResizeRows = false;
            this.dtgIngredientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgIngredientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgIngredientes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._IdProducto,
            this.Nombre,
            this.Cantidad});
            this.dtgIngredientes.Location = new System.Drawing.Point(3, 41);
            this.dtgIngredientes.MultiSelect = false;
            this.dtgIngredientes.Name = "dtgIngredientes";
            this.dtgIngredientes.RowHeadersVisible = false;
            this.dtgIngredientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgIngredientes.Size = new System.Drawing.Size(463, 205);
            this.dtgIngredientes.TabIndex = 2;
            this.dtgIngredientes.TabStop = false;
            // 
            // _IdProducto
            // 
            this._IdProducto.DataPropertyName = "_IdProducto";
            this._IdProducto.HeaderText = "_IdProducto";
            this._IdProducto.Name = "_IdProducto";
            this._IdProducto.Visible = false;
            // 
            // Nombre
            // 
            this.Nombre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Nombre.DataPropertyName = "Nombre";
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            // 
            // Cantidad
            // 
            this.Cantidad.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Cantidad.DataPropertyName = "Cantidad";
            this.Cantidad.HeaderText = "Cantidad";
            this.Cantidad.Name = "Cantidad";
            this.Cantidad.Width = 74;
            // 
            // toolStrip2
            // 
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnAgregarIngrediente,
            this.toolStripSeparator2,
            this.btnBorrarIngrediente});
            this.toolStrip2.Location = new System.Drawing.Point(3, 16);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(471, 25);
            this.toolStrip2.TabIndex = 1;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // btnAgregarIngrediente
            // 
            this.btnAgregarIngrediente.Image = global::VenetoDigital.UI.Properties.Resources._205;
            this.btnAgregarIngrediente.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAgregarIngrediente.Name = "btnAgregarIngrediente";
            this.btnAgregarIngrediente.Size = new System.Drawing.Size(69, 22);
            this.btnAgregarIngrediente.Text = "Agregar";
            this.btnAgregarIngrediente.Click += new System.EventHandler(this.btnAgregarIngrediente_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // btnBorrarIngrediente
            // 
            this.btnBorrarIngrediente.Image = global::VenetoDigital.UI.Properties.Resources._258;
            this.btnBorrarIngrediente.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnBorrarIngrediente.Name = "btnBorrarIngrediente";
            this.btnBorrarIngrediente.Size = new System.Drawing.Size(59, 22);
            this.btnBorrarIngrediente.Text = "Borrar";
            this.btnBorrarIngrediente.Click += new System.EventHandler(this.btnBorrarIngrediente_Click);
            // 
            // tbpGustosSel
            // 
            this.tbpGustosSel.Controls.Add(this.txtCantidadGustosSeleccionables);
            this.tbpGustosSel.Controls.Add(this.label14);
            this.tbpGustosSel.Controls.Add(this.gbGustosSeleccionables);
            this.tbpGustosSel.Location = new System.Drawing.Point(4, 22);
            this.tbpGustosSel.Name = "tbpGustosSel";
            this.tbpGustosSel.Padding = new System.Windows.Forms.Padding(3);
            this.tbpGustosSel.Size = new System.Drawing.Size(489, 286);
            this.tbpGustosSel.TabIndex = 4;
            this.tbpGustosSel.Text = "GustosSeleccionables";
            this.tbpGustosSel.UseVisualStyleBackColor = true;
            // 
            // txtCantidadGustosSeleccionables
            // 
            this.txtCantidadGustosSeleccionables.Location = new System.Drawing.Point(87, 253);
            this.txtCantidadGustosSeleccionables.MaxLength = 2;
            this.txtCantidadGustosSeleccionables.Name = "txtCantidadGustosSeleccionables";
            this.txtCantidadGustosSeleccionables.Size = new System.Drawing.Size(70, 20);
            this.txtCantidadGustosSeleccionables.TabIndex = 7;
            this.txtCantidadGustosSeleccionables.Text = "1";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(28, 257);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(52, 13);
            this.label14.TabIndex = 6;
            this.label14.Text = "Cantidad:";
            // 
            // gbGustosSeleccionables
            // 
            this.gbGustosSeleccionables.Controls.Add(this.dtgGustoSeleccionables);
            this.gbGustosSeleccionables.Controls.Add(this.toolStrip1);
            this.gbGustosSeleccionables.Location = new System.Drawing.Point(3, 6);
            this.gbGustosSeleccionables.Name = "gbGustosSeleccionables";
            this.gbGustosSeleccionables.Size = new System.Drawing.Size(483, 231);
            this.gbGustosSeleccionables.TabIndex = 1;
            this.gbGustosSeleccionables.TabStop = false;
            this.gbGustosSeleccionables.Text = "Gustos disponibles para Selección:";
            // 
            // dtgGustoSeleccionables
            // 
            this.dtgGustoSeleccionables.AllowUserToAddRows = false;
            this.dtgGustoSeleccionables.AllowUserToDeleteRows = false;
            this.dtgGustoSeleccionables.AllowUserToResizeColumns = false;
            this.dtgGustoSeleccionables.AllowUserToResizeRows = false;
            this.dtgGustoSeleccionables.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgGustoSeleccionables.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgGustoSeleccionables.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._IdProductoGS,
            this.dataGridViewTextBoxColumn2});
            this.dtgGustoSeleccionables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgGustoSeleccionables.Location = new System.Drawing.Point(3, 41);
            this.dtgGustoSeleccionables.MultiSelect = false;
            this.dtgGustoSeleccionables.Name = "dtgGustoSeleccionables";
            this.dtgGustoSeleccionables.ReadOnly = true;
            this.dtgGustoSeleccionables.RowHeadersVisible = false;
            this.dtgGustoSeleccionables.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgGustoSeleccionables.Size = new System.Drawing.Size(477, 187);
            this.dtgGustoSeleccionables.TabIndex = 2;
            this.dtgGustoSeleccionables.TabStop = false;
            // 
            // _IdProductoGS
            // 
            this._IdProductoGS.DataPropertyName = "_IdProducto";
            this._IdProductoGS.HeaderText = "_IdProducto";
            this._IdProductoGS.Name = "_IdProductoGS";
            this._IdProductoGS.ReadOnly = true;
            this._IdProductoGS.Visible = false;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Nombre";
            this.dataGridViewTextBoxColumn2.HeaderText = "Nombre";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnAgregarGustos,
            this.toolStripSeparator1,
            this.btnQuitarGusto});
            this.toolStrip1.Location = new System.Drawing.Point(3, 16);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(477, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnAgregarGustos
            // 
            this.btnAgregarGustos.Image = global::VenetoDigital.UI.Properties.Resources._205;
            this.btnAgregarGustos.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAgregarGustos.Name = "btnAgregarGustos";
            this.btnAgregarGustos.Size = new System.Drawing.Size(69, 22);
            this.btnAgregarGustos.Text = "Agregar";
            this.btnAgregarGustos.Click += new System.EventHandler(this.btnAgregarGustos_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // btnQuitarGusto
            // 
            this.btnQuitarGusto.Image = global::VenetoDigital.UI.Properties.Resources._258;
            this.btnQuitarGusto.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnQuitarGusto.Name = "btnQuitarGusto";
            this.btnQuitarGusto.Size = new System.Drawing.Size(59, 22);
            this.btnQuitarGusto.Text = "Borrar";
            this.btnQuitarGusto.Click += new System.EventHandler(this.btnQuitarGusto_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(324, 330);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(405, 330);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(104, 23);
            this.btnAceptar.TabIndex = 2;
            this.btnAceptar.Text = "Guardar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // ttMensaje
            // 
            this.ttMensaje.IsBalloon = true;
            this.ttMensaje.ShowAlways = true;
            this.ttMensaje.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.ttMensaje.ToolTipTitle = "Información";
            // 
            // frmDetalleProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(519, 360);
            this.ControlBox = false;
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.tabControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmDetalleProductos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Detalle Producto:";
            this.Load += new System.EventHandler(this.frmDetalleProductos_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmDetalleProductos_KeyDown);
            this.tabControl.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.gbDepositos.ResumeLayout(false);
            this.gbDepositos.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ndCantidad)).EndInit();
            this.gbPeso.ResumeLayout(false);
            this.gbPeso.PerformLayout();
            this.gbStock.ResumeLayout(false);
            this.gbStock.PerformLayout();
            this.tbpIngredientes.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgIngredientes)).EndInit();
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.tbpGustosSel.ResumeLayout(false);
            this.tbpGustosSel.PerformLayout();
            this.gbGustosSeleccionables.ResumeLayout(false);
            this.gbGustosSeleccionables.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgGustoSeleccionables)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tbpIngredientes;
        private System.Windows.Forms.Label label5;
        private ControlesVD.TextBoxStandard txtCodigo;
        private ControlesVD.TextBoxStandard txtNombre;
        private System.Windows.Forms.ComboBox cmbFamilia;
        private System.Windows.Forms.ComboBox cmbSubFamilia;
        private ControlesVD.TextBoxStandard txtCodigoDeBarras;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private ControlesVD.TextBoxStandardDecimals txtPrecioDelivery;
        private ControlesVD.TextBoxStandardDecimals txtPrecioMostrador;
        private System.Windows.Forms.GroupBox gbStock;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private ControlesVD.TextBoxStandardOnlyNumbers txtMaximo;
        private ControlesVD.TextBoxStandardOnlyNumbers txtMinimo;
        private ControlesVD.TextBoxStandardOnlyNumbers txtStockTotal;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton btnAgregarIngrediente;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton btnBorrarIngrediente;
        private System.Windows.Forms.DataGridView dtgIngredientes;
        private System.Windows.Forms.GroupBox gbPeso;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnDescontar;
        private System.Windows.Forms.Label lblProductoDependiente;
        private System.Windows.Forms.Button btnDeseleccionar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown ndCantidad;
        private System.Windows.Forms.ListBox lstCodigosTentativos;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn _IdProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private ControlesVD.TextBoxStandardDecimals txtPeso;
        private System.Windows.Forms.TabPage tbpGustosSel;
        private System.Windows.Forms.GroupBox gbGustosSeleccionables;
        private System.Windows.Forms.DataGridView dtgGustoSeleccionables;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnAgregarGustos;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton btnQuitarGusto;
        private System.Windows.Forms.DataGridViewTextBoxColumn _IdProductoGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblTentativos;
        private ControlesVD.TextBoxStandardOnlyNumbers txtCantidadGustosSeleccionables;
        private System.Windows.Forms.Label label14;
        private ControlesVD.TextBoxStandardDecimals txtDescuentoMostrador;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private ControlesVD.TextBoxStandard txtCodFabrica;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.RichTextBox txtDescripcion;
        private System.Windows.Forms.GroupBox gbDepositos;
        private System.Windows.Forms.Label label20;
        private ControlesVD.TextBoxStandardOnlyNumbers txtAbiertos;
        private ControlesVD.TextBoxStandard txtAbreviaturaFiscal;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.ToolTip ttMensaje;
    }
}