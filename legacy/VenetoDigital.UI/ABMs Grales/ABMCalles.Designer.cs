namespace VenetoDigital.UI
{
    partial class ABMCalles
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.dtgListado = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.panelFiltro = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbFiltroProvincia = new System.Windows.Forms.ComboBox();
            this.cmbFiltroLocalidad = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNombre = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelInformacion.SuspendLayout();
            this.panelEdicion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.panelFiltro.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelInformacion
            // 
            this.panelInformacion.Controls.Add(this.dtgListado);
            this.panelInformacion.Location = new System.Drawing.Point(0, 138);
            this.panelInformacion.Size = new System.Drawing.Size(1008, 390);
            // 
            // panelEdicion
            // 
            this.panelEdicion.Controls.Add(this.txtNombre);
            this.panelEdicion.Controls.Add(this.label1);
            this.panelEdicion.Location = new System.Drawing.Point(0, 85);
            this.panelEdicion.Size = new System.Drawing.Size(1008, 47);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nombre:";
            // 
            // dtgListado
            // 
            this.dtgListado.AllowUserToAddRows = false;
            this.dtgListado.AllowUserToDeleteRows = false;
            this.dtgListado.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtgListado.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgListado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.Nombre});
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
            this.dtgListado.Size = new System.Drawing.Size(1008, 390);
            this.dtgListado.TabIndex = 0;
            // 
            // panelFiltro
            // 
            this.panelFiltro.Controls.Add(this.label3);
            this.panelFiltro.Controls.Add(this.cmbFiltroProvincia);
            this.panelFiltro.Controls.Add(this.cmbFiltroLocalidad);
            this.panelFiltro.Controls.Add(this.label2);
            this.panelFiltro.Location = new System.Drawing.Point(0, 35);
            this.panelFiltro.Name = "panelFiltro";
            this.panelFiltro.Size = new System.Drawing.Size(739, 44);
            this.panelFiltro.TabIndex = 5;
            this.panelFiltro.TabStop = false;
            this.panelFiltro.Text = "Filtros";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Provincia:";
            // 
            // cmbFiltroProvincia
            // 
            this.cmbFiltroProvincia.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFiltroProvincia.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFiltroProvincia.DisplayMember = "Nombre";
            this.cmbFiltroProvincia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroProvincia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbFiltroProvincia.FormattingEnabled = true;
            this.cmbFiltroProvincia.Location = new System.Drawing.Point(82, 13);
            this.cmbFiltroProvincia.Name = "cmbFiltroProvincia";
            this.cmbFiltroProvincia.Size = new System.Drawing.Size(243, 21);
            this.cmbFiltroProvincia.TabIndex = 1;
            this.cmbFiltroProvincia.ValueMember = "Id";
            this.cmbFiltroProvincia.SelectionChangeCommitted += new System.EventHandler(this.cmbFiltroProvincia_SelectionChangeCommitted);
            this.cmbFiltroProvincia.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbFiltroProvincia_KeyDown);
            // 
            // cmbFiltroLocalidad
            // 
            this.cmbFiltroLocalidad.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFiltroLocalidad.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFiltroLocalidad.DisplayMember = "Nombre";
            this.cmbFiltroLocalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroLocalidad.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbFiltroLocalidad.FormattingEnabled = true;
            this.cmbFiltroLocalidad.Location = new System.Drawing.Point(416, 13);
            this.cmbFiltroLocalidad.Name = "cmbFiltroLocalidad";
            this.cmbFiltroLocalidad.Size = new System.Drawing.Size(243, 21);
            this.cmbFiltroLocalidad.TabIndex = 2;
            this.cmbFiltroLocalidad.ValueMember = "Id";
            this.cmbFiltroLocalidad.SelectionChangeCommitted += new System.EventHandler(this.cmbFiltroLocalidad_SelectionChangeCommitted);
            this.cmbFiltroLocalidad.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbFiltroLocalidad_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(348, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Localidad:";
            // 
            // txtNombre
            // 
            this.txtNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNombre.Location = new System.Drawing.Point(82, 12);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(243, 20);
            this.txtNombre.TabIndex = 2;
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Id.Visible = false;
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
            // ABMCalles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1020, 553);
            this.Controls.Add(this.panelFiltro);
            this.KeyPreview = true;
            this.Location = new System.Drawing.Point(0, 0);
            this.Name = "ABMCalles";
            this.Text = "VenetoDigital-Calles";
            this.Load += new System.EventHandler(this.ABMCalles_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ABMCalles_KeyDown);
            this.Controls.SetChildIndex(this.panelInformacion, 0);
            this.Controls.SetChildIndex(this.panelEdicion, 0);
            this.Controls.SetChildIndex(this.panelFiltro, 0);
            this.panelInformacion.ResumeLayout(false);
            this.panelEdicion.ResumeLayout(false);
            this.panelEdicion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.panelFiltro.ResumeLayout(false);
            this.panelFiltro.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private VenetoDigital.UI.ControlesVD.GrillaStandard dtgListado;
        private System.Windows.Forms.GroupBox panelFiltro;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbFiltroProvincia;
        private System.Windows.Forms.ComboBox cmbFiltroLocalidad;
        private System.Windows.Forms.Label label2;
        private VenetoDigital.UI.ControlesVD.TextBoxStandard txtNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
    }
}
