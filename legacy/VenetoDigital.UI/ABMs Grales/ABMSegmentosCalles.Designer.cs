namespace VenetoDigital.UI
{
    partial class ABMSegmentosCalles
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
            this.dtgListado = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbCalles = new System.Windows.Forms.ComboBox();
            this.panelFiltro = new System.Windows.Forms.GroupBox();
            this.cmbFiltroLocalidad = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbFiltroProvincia = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbSubZonas = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.msktxtNumeroInicio = new System.Windows.Forms.TextBox();
            this.msktxtNumeroFin = new System.Windows.Forms.TextBox();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Inicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Fin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Calle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubZona = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelInformacion.SuspendLayout();
            this.panelEdicion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.panelFiltro.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelInformacion
            // 
            this.panelInformacion.Controls.Add(this.dtgListado);
            this.panelInformacion.Location = new System.Drawing.Point(0, 158);
            this.panelInformacion.Size = new System.Drawing.Size(913, 312);
            // 
            // panelEdicion
            // 
            this.panelEdicion.Controls.Add(this.msktxtNumeroFin);
            this.panelEdicion.Controls.Add(this.msktxtNumeroInicio);
            this.panelEdicion.Controls.Add(this.cmbSubZonas);
            this.panelEdicion.Controls.Add(this.label6);
            this.panelEdicion.Controls.Add(this.cmbCalles);
            this.panelEdicion.Controls.Add(this.label3);
            this.panelEdicion.Controls.Add(this.label2);
            this.panelEdicion.Controls.Add(this.label1);
            this.panelEdicion.Location = new System.Drawing.Point(0, 89);
            this.panelEdicion.Size = new System.Drawing.Size(913, 63);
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
            this.Nombre,
            this.Inicio,
            this.Fin,
            this.Calle,
            this.SubZona});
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
            this.dtgListado.Size = new System.Drawing.Size(913, 312);
            this.dtgListado.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Calle: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(333, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Numero Inicio: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(338, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Numero Fin: ";
            // 
            // cmbCalles
            // 
            this.cmbCalles.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCalles.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCalles.DisplayMember = "Nombre";
            this.cmbCalles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCalles.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbCalles.FormattingEnabled = true;
            this.cmbCalles.Location = new System.Drawing.Point(90, 8);
            this.cmbCalles.Name = "cmbCalles";
            this.cmbCalles.Size = new System.Drawing.Size(228, 21);
            this.cmbCalles.TabIndex = 8;
            this.cmbCalles.ValueMember = "Id";
            // 
            // panelFiltro
            // 
            this.panelFiltro.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelFiltro.Controls.Add(this.cmbFiltroLocalidad);
            this.panelFiltro.Controls.Add(this.label5);
            this.panelFiltro.Controls.Add(this.cmbFiltroProvincia);
            this.panelFiltro.Controls.Add(this.label4);
            this.panelFiltro.Location = new System.Drawing.Point(0, 28);
            this.panelFiltro.Name = "panelFiltro";
            this.panelFiltro.Size = new System.Drawing.Size(913, 60);
            this.panelFiltro.TabIndex = 7;
            this.panelFiltro.TabStop = false;
            this.panelFiltro.Text = "Filtros";
            // 
            // cmbFiltroLocalidad
            // 
            this.cmbFiltroLocalidad.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFiltroLocalidad.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFiltroLocalidad.DisplayMember = "Nombre";
            this.cmbFiltroLocalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroLocalidad.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbFiltroLocalidad.FormattingEnabled = true;
            this.cmbFiltroLocalidad.Location = new System.Drawing.Point(309, 24);
            this.cmbFiltroLocalidad.Name = "cmbFiltroLocalidad";
            this.cmbFiltroLocalidad.Size = new System.Drawing.Size(157, 21);
            this.cmbFiltroLocalidad.TabIndex = 9;
            this.cmbFiltroLocalidad.ValueMember = "Id";
            this.cmbFiltroLocalidad.SelectionChangeCommitted += new System.EventHandler(this.cmbFiltroLocalidad_SelectionChangeCommitted);
            this.cmbFiltroLocalidad.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbFiltroLocalidad_KeyDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(249, 28);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Localidad:";
            // 
            // cmbFiltroProvincia
            // 
            this.cmbFiltroProvincia.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFiltroProvincia.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFiltroProvincia.DisplayMember = "Nombre";
            this.cmbFiltroProvincia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroProvincia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbFiltroProvincia.FormattingEnabled = true;
            this.cmbFiltroProvincia.Location = new System.Drawing.Point(69, 24);
            this.cmbFiltroProvincia.Name = "cmbFiltroProvincia";
            this.cmbFiltroProvincia.Size = new System.Drawing.Size(157, 21);
            this.cmbFiltroProvincia.TabIndex = 7;
            this.cmbFiltroProvincia.ValueMember = "Id";
            this.cmbFiltroProvincia.SelectionChangeCommitted += new System.EventHandler(this.cmbFiltroProvincia_SelectionChangeCommitted);
            this.cmbFiltroProvincia.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbFiltroProvincia_KeyDown);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Provincia:";
            // 
            // cmbSubZonas
            // 
            this.cmbSubZonas.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSubZonas.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSubZonas.DisplayMember = "Nombre";
            this.cmbSubZonas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubZonas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbSubZonas.FormattingEnabled = true;
            this.cmbSubZonas.Location = new System.Drawing.Point(90, 34);
            this.cmbSubZonas.Name = "cmbSubZonas";
            this.cmbSubZonas.Size = new System.Drawing.Size(228, 21);
            this.cmbSubZonas.TabIndex = 10;
            this.cmbSubZonas.ValueMember = "Id";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 38);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "SubZona";
            // 
            // msktxtNumeroInicio
            // 
            this.msktxtNumeroInicio.Location = new System.Drawing.Point(423, 8);
            this.msktxtNumeroInicio.MaxLength = 5;
            this.msktxtNumeroInicio.Name = "msktxtNumeroInicio";
            this.msktxtNumeroInicio.Size = new System.Drawing.Size(100, 20);
            this.msktxtNumeroInicio.TabIndex = 11;
            this.msktxtNumeroInicio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.msktxtNumeroInicio_KeyPress);
            // 
            // msktxtNumeroFin
            // 
            this.msktxtNumeroFin.Location = new System.Drawing.Point(423, 34);
            this.msktxtNumeroFin.MaxLength = 5;
            this.msktxtNumeroFin.Name = "msktxtNumeroFin";
            this.msktxtNumeroFin.Size = new System.Drawing.Size(100, 20);
            this.msktxtNumeroFin.TabIndex = 12;
            this.msktxtNumeroFin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.msktxtNumeroFin_KeyPress);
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
            // Inicio
            // 
            this.Inicio.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Inicio.DataPropertyName = "Inicio";
            this.Inicio.HeaderText = "Inicio";
            this.Inicio.Name = "Inicio";
            this.Inicio.ReadOnly = true;
            this.Inicio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Inicio.Width = 38;
            // 
            // Fin
            // 
            this.Fin.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Fin.DataPropertyName = "Fin";
            this.Fin.HeaderText = "Fin";
            this.Fin.Name = "Fin";
            this.Fin.ReadOnly = true;
            this.Fin.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Fin.Width = 27;
            // 
            // Calle
            // 
            this.Calle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Calle.DataPropertyName = "Calle";
            this.Calle.HeaderText = "Calle";
            this.Calle.Name = "Calle";
            this.Calle.ReadOnly = true;
            this.Calle.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Calle.Width = 36;
            // 
            // SubZona
            // 
            this.SubZona.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.SubZona.DataPropertyName = "SubZona";
            this.SubZona.HeaderText = "SubZona";
            this.SubZona.Name = "SubZona";
            this.SubZona.ReadOnly = true;
            this.SubZona.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.SubZona.Width = 57;
            // 
            // ABMSegmentosCalles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(913, 476);
            this.Controls.Add(this.panelFiltro);
            this.Location = new System.Drawing.Point(0, 0);
            this.Name = "ABMSegmentosCalles";
            this.Text = "ABMSegmentosCalles";
            this.Load += new System.EventHandler(this.ABMSegmentosCalles_Load);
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

        private VenetoDigital.UI.ControlesVD.GrillaStandard dtgListado;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbCalles;
        private System.Windows.Forms.GroupBox panelFiltro;
        private System.Windows.Forms.ComboBox cmbFiltroLocalidad;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbFiltroProvincia;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbSubZonas;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox msktxtNumeroInicio;
        private System.Windows.Forms.TextBox msktxtNumeroFin;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Inicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Fin;
        private System.Windows.Forms.DataGridViewTextBoxColumn Calle;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubZona;
    }
}