namespace VenetoDigital.UI.Moviles
{
    partial class frmBuscarMovil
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBuscarMovil));
            this.dtgListado = new VenetoDigital.UI.ControlesVD.GrillaStandard();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Numero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Entregas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalMP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalEfvoMP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalConTkt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalSinTkt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalAsignado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgListado
            // 
            this.dtgListado.AllowUserToAddRows = false;
            this.dtgListado.AllowUserToDeleteRows = false;
            this.dtgListado.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dtgListado.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgListado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dtgListado.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Green;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Green;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgListado.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dtgListado.ColumnHeadersHeight = 34;
            this.dtgListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dtgListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.Numero,
            this.Nombre,
            this.Entregas,
            this.TotalMP,
            this.TotalEfvoMP,
            this.TotalConTkt,
            this.TotalSinTkt,
            this.TotalAsignado});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgListado.DefaultCellStyle = dataGridViewCellStyle4;
            this.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgListado.Location = new System.Drawing.Point(0, 0);
            this.dtgListado.MultiSelect = false;
            this.dtgListado.Name = "dtgListado";
            this.dtgListado.ReadOnly = true;
            this.dtgListado.RowHeadersVisible = false;
            this.dtgListado.RowHeadersWidth = 60;
            this.dtgListado.RowTemplate.Height = 20;
            this.dtgListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgListado.Size = new System.Drawing.Size(847, 320);
            this.dtgListado.TabIndex = 0;
            this.dtgListado.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgListado_CellDoubleClick);
            // 
            // id
            // 
            this.id.DataPropertyName = "Id";
            this.id.HeaderText = "Id";
            this.id.Name = "id";
            this.id.ReadOnly = true;
            this.id.Visible = false;
            this.id.Width = 41;
            // 
            // Numero
            // 
            this.Numero.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Numero.DataPropertyName = "Numero";
            this.Numero.HeaderText = "Numero";
            this.Numero.Name = "Numero";
            this.Numero.ReadOnly = true;
            this.Numero.Width = 69;
            // 
            // Nombre
            // 
            this.Nombre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Nombre.DataPropertyName = "Nombre";
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            // 
            // Entregas
            // 
            this.Entregas.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Entregas.DataPropertyName = "Entregas";
            this.Entregas.HeaderText = "Entregas";
            this.Entregas.MinimumWidth = 60;
            this.Entregas.Name = "Entregas";
            this.Entregas.ReadOnly = true;
            this.Entregas.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Entregas.Width = 60;
            // 
            // TotalMP
            // 
            this.TotalMP.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.TotalMP.HeaderText = "Total MP";
            this.TotalMP.MinimumWidth = 75;
            this.TotalMP.Name = "TotalMP";
            this.TotalMP.ReadOnly = true;
            this.TotalMP.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TotalMP.Width = 75;
            // 
            // TotalEfvoMP
            // 
            this.TotalEfvoMP.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.TotalEfvoMP.DataPropertyName = "TotalEfvoMP";
            this.TotalEfvoMP.HeaderText = "Total Efvo MP";
            this.TotalEfvoMP.MinimumWidth = 75;
            this.TotalEfvoMP.Name = "TotalEfvoMP";
            this.TotalEfvoMP.ReadOnly = true;
            this.TotalEfvoMP.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TotalEfvoMP.Width = 75;
            // 
            // TotalConTkt
            // 
            this.TotalConTkt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.TotalConTkt.HeaderText = "Total con Tkt";
            this.TotalConTkt.MinimumWidth = 75;
            this.TotalConTkt.Name = "TotalConTkt";
            this.TotalConTkt.ReadOnly = true;
            this.TotalConTkt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TotalConTkt.Width = 75;
            // 
            // TotalSinTkt
            // 
            this.TotalSinTkt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.TotalSinTkt.HeaderText = "Total S/tkt";
            this.TotalSinTkt.MinimumWidth = 75;
            this.TotalSinTkt.Name = "TotalSinTkt";
            this.TotalSinTkt.ReadOnly = true;
            this.TotalSinTkt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TotalSinTkt.Width = 75;
            // 
            // TotalAsignado
            // 
            this.TotalAsignado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.TotalAsignado.DataPropertyName = "TotalAsignado";
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalAsignado.DefaultCellStyle = dataGridViewCellStyle3;
            this.TotalAsignado.HeaderText = "Total Movil";
            this.TotalAsignado.MinimumWidth = 100;
            this.TotalAsignado.Name = "TotalAsignado";
            this.TotalAsignado.ReadOnly = true;
            this.TotalAsignado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // frmBuscarMovil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(847, 320);
            this.ControlBox = false;
            this.Controls.Add(this.dtgListado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmBuscarMovil";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Seleccionar Movil";
            this.Load += new System.EventHandler(this.frmBuscarMovil_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmBuscarMovil_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dtgListado)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ControlesVD.GrillaStandard dtgListado;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Numero;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Entregas;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalMP;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalEfvoMP;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalConTkt;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalSinTkt;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalAsignado;
    }
}