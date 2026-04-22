namespace VenetoDigital.UI.Pedidos
{
    partial class frmBusquedaProductos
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
            System.Windows.Forms.Label codigoLabel;
            System.Windows.Forms.Label nombreLabel;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label subFamiliaLabel;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBusquedaProductos));
            this.codigoTextBox = new System.Windows.Forms.TextBox();
            this.nombreTextBox = new System.Windows.Forms.TextBox();
            this.familiaComboBox = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.subFamiliaComboBox = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.productoDataGridView = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioDelivery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioMostrador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbPromociones = new System.Windows.Forms.GroupBox();
            this.dtgPromociones = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.pNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pPrecioDelivery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pPrecioMostrador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            codigoLabel = new System.Windows.Forms.Label();
            nombreLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            subFamiliaLabel = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.productoDataGridView)).BeginInit();
            this.gbPromociones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgPromociones)).BeginInit();
            this.SuspendLayout();
            // 
            // codigoLabel
            // 
            codigoLabel.AutoSize = true;
            codigoLabel.Location = new System.Drawing.Point(226, 23);
            codigoLabel.Name = "codigoLabel";
            codigoLabel.Size = new System.Drawing.Size(43, 13);
            codigoLabel.TabIndex = 4;
            codigoLabel.Text = "Codigo:";
            // 
            // nombreLabel
            // 
            nombreLabel.AutoSize = true;
            nombreLabel.Location = new System.Drawing.Point(11, 23);
            nombreLabel.Name = "nombreLabel";
            nombreLabel.Size = new System.Drawing.Size(47, 13);
            nombreLabel.TabIndex = 6;
            nombreLabel.Text = "Nombre:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(30, 25);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(42, 13);
            label1.TabIndex = 8;
            label1.Text = "Familia:";
            // 
            // subFamiliaLabel
            // 
            subFamiliaLabel.AutoSize = true;
            subFamiliaLabel.Location = new System.Drawing.Point(13, 57);
            subFamiliaLabel.Name = "subFamiliaLabel";
            subFamiliaLabel.Size = new System.Drawing.Size(64, 13);
            subFamiliaLabel.TabIndex = 2;
            subFamiliaLabel.Text = "Sub Familia:";
            // 
            // codigoTextBox
            // 
            this.codigoTextBox.Location = new System.Drawing.Point(272, 19);
            this.codigoTextBox.Name = "codigoTextBox";
            this.codigoTextBox.Size = new System.Drawing.Size(148, 20);
            this.codigoTextBox.TabIndex = 1;
            this.codigoTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.codigoTextBox_KeyDown);
            // 
            // nombreTextBox
            // 
            this.nombreTextBox.Location = new System.Drawing.Point(61, 19);
            this.nombreTextBox.Name = "nombreTextBox";
            this.nombreTextBox.Size = new System.Drawing.Size(148, 20);
            this.nombreTextBox.TabIndex = 0;
            this.nombreTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.nombreTextBox_KeyDown);
            // 
            // familiaComboBox
            // 
            this.familiaComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.familiaComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.familiaComboBox.DisplayMember = "Nombre";
            this.familiaComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.familiaComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.familiaComboBox.FormattingEnabled = true;
            this.familiaComboBox.Location = new System.Drawing.Point(83, 21);
            this.familiaComboBox.Name = "familiaComboBox";
            this.familiaComboBox.Size = new System.Drawing.Size(176, 21);
            this.familiaComboBox.TabIndex = 2;
            this.familiaComboBox.TabStop = false;
            this.familiaComboBox.ValueMember = "Id";
            this.familiaComboBox.SelectionChangeCommitted += new System.EventHandler(this.familiaComboBox_SelectionChangeCommitted);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(subFamiliaLabel);
            this.groupBox1.Controls.Add(label1);
            this.groupBox1.Controls.Add(this.subFamiliaComboBox);
            this.groupBox1.Controls.Add(this.familiaComboBox);
            this.groupBox1.Location = new System.Drawing.Point(459, 9);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(278, 85);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filtro:";
            // 
            // subFamiliaComboBox
            // 
            this.subFamiliaComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.subFamiliaComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.subFamiliaComboBox.DisplayMember = "Nombre";
            this.subFamiliaComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.subFamiliaComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.subFamiliaComboBox.FormattingEnabled = true;
            this.subFamiliaComboBox.Location = new System.Drawing.Point(83, 53);
            this.subFamiliaComboBox.Name = "subFamiliaComboBox";
            this.subFamiliaComboBox.Size = new System.Drawing.Size(176, 21);
            this.subFamiliaComboBox.TabIndex = 3;
            this.subFamiliaComboBox.TabStop = false;
            this.subFamiliaComboBox.ValueMember = "Id";
            this.subFamiliaComboBox.SelectedIndexChanged += new System.EventHandler(this.subFamiliaComboBox_SelectedIndexChanged);
            this.subFamiliaComboBox.SelectionChangeCommitted += new System.EventHandler(this.subFamiliaComboBox_SelectionChangeCommitted);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.productoDataGridView);
            this.panel1.Location = new System.Drawing.Point(12, 100);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(725, 235);
            this.panel1.TabIndex = 10;
            // 
            // productoDataGridView
            // 
            this.productoDataGridView.AllowUserToAddRows = false;
            this.productoDataGridView.AllowUserToDeleteRows = false;
            this.productoDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.productoDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.productoDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.productoDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.productoDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.productoDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.Codigo,
            this.Nombre,
            this.PrecioDelivery,
            this.PrecioMostrador});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.productoDataGridView.DefaultCellStyle = dataGridViewCellStyle2;
            this.productoDataGridView.Location = new System.Drawing.Point(0, 0);
            this.productoDataGridView.MultiSelect = false;
            this.productoDataGridView.Name = "productoDataGridView";
            this.productoDataGridView.ReadOnly = true;
            this.productoDataGridView.RowHeadersVisible = false;
            this.productoDataGridView.RowTemplate.Height = 20;
            this.productoDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.productoDataGridView.Size = new System.Drawing.Size(725, 235);
            this.productoDataGridView.TabIndex = 2;
            this.productoDataGridView.DoubleClick += new System.EventHandler(this.productoDataGridView_DoubleClick);
            this.productoDataGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.productoDataGridView_KeyDown);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.Visible = false;
            this.Id.Width = 22;
            // 
            // Codigo
            // 
            this.Codigo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Codigo.DataPropertyName = "Codigo";
            this.Codigo.HeaderText = "Codigo";
            this.Codigo.Name = "Codigo";
            this.Codigo.ReadOnly = true;
            this.Codigo.Width = 65;
            // 
            // Nombre
            // 
            this.Nombre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Nombre.DataPropertyName = "Nombre";
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            // 
            // PrecioDelivery
            // 
            this.PrecioDelivery.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.PrecioDelivery.DataPropertyName = "PrecioDelivery";
            this.PrecioDelivery.HeaderText = "Precio Delivery";
            this.PrecioDelivery.Name = "PrecioDelivery";
            this.PrecioDelivery.ReadOnly = true;
            this.PrecioDelivery.Width = 95;
            // 
            // PrecioMostrador
            // 
            this.PrecioMostrador.DataPropertyName = "PrecioMostrador";
            this.PrecioMostrador.HeaderText = "Precio Mostrador";
            this.PrecioMostrador.Name = "PrecioMostrador";
            this.PrecioMostrador.ReadOnly = true;
            this.PrecioMostrador.Width = 103;
            // 
            // gbPromociones
            // 
            this.gbPromociones.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbPromociones.Controls.Add(this.dtgPromociones);
            this.gbPromociones.Location = new System.Drawing.Point(12, 341);
            this.gbPromociones.Name = "gbPromociones";
            this.gbPromociones.Size = new System.Drawing.Size(725, 167);
            this.gbPromociones.TabIndex = 11;
            this.gbPromociones.TabStop = false;
            this.gbPromociones.Text = "Promos";
            this.gbPromociones.Visible = false;
            // 
            // dtgPromociones
            // 
            this.dtgPromociones.AllowUserToAddRows = false;
            this.dtgPromociones.AllowUserToDeleteRows = false;
            this.dtgPromociones.AllowUserToResizeRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dtgPromociones.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dtgPromociones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dtgPromociones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgPromociones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.pNombre,
            this.pPrecioDelivery,
            this.pPrecioMostrador});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgPromociones.DefaultCellStyle = dataGridViewCellStyle4;
            this.dtgPromociones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgPromociones.Location = new System.Drawing.Point(3, 16);
            this.dtgPromociones.MultiSelect = false;
            this.dtgPromociones.Name = "dtgPromociones";
            this.dtgPromociones.ReadOnly = true;
            this.dtgPromociones.RowHeadersVisible = false;
            this.dtgPromociones.RowTemplate.Height = 20;
            this.dtgPromociones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgPromociones.Size = new System.Drawing.Size(719, 148);
            this.dtgPromociones.TabIndex = 3;
            // 
            // pNombre
            // 
            this.pNombre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.pNombre.DataPropertyName = "Nombre";
            this.pNombre.HeaderText = "Nombre";
            this.pNombre.Name = "pNombre";
            this.pNombre.ReadOnly = true;
            // 
            // pPrecioDelivery
            // 
            this.pPrecioDelivery.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.pPrecioDelivery.DataPropertyName = "Delivery";
            this.pPrecioDelivery.HeaderText = "Precio Delivery";
            this.pPrecioDelivery.Name = "pPrecioDelivery";
            this.pPrecioDelivery.ReadOnly = true;
            this.pPrecioDelivery.Width = 95;
            // 
            // pPrecioMostrador
            // 
            this.pPrecioMostrador.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.pPrecioMostrador.DataPropertyName = "Mostrador";
            this.pPrecioMostrador.HeaderText = "Precio Mostrador";
            this.pPrecioMostrador.Name = "pPrecioMostrador";
            this.pPrecioMostrador.ReadOnly = true;
            this.pPrecioMostrador.Width = 103;
            // 
            // frmBusquedaProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(747, 516);
            this.Controls.Add(this.gbPromociones);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(nombreLabel);
            this.Controls.Add(this.nombreTextBox);
            this.Controls.Add(codigoLabel);
            this.Controls.Add(this.codigoTextBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmBusquedaProductos";
            this.Text = "Seleccionar Productos";
            this.Load += new System.EventHandler(this.frmBusquedaProductos_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmBusquedaProductos_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.productoDataGridView)).EndInit();
            this.gbPromociones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgPromociones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox codigoTextBox;
        private System.Windows.Forms.TextBox nombreTextBox;
        private System.Windows.Forms.ComboBox familiaComboBox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox subFamiliaComboBox;
        private ControlesVD.GrillaStandard productoDataGridView;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioDelivery;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioMostrador;
        private System.Windows.Forms.GroupBox gbPromociones;
        private ControlesVD.GrillaStandard dtgPromociones;
        private System.Windows.Forms.DataGridViewTextBoxColumn pNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn pPrecioDelivery;
        private System.Windows.Forms.DataGridViewTextBoxColumn pPrecioMostrador;
    }
}