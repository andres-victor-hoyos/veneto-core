namespace VenetoDigital.UI.CajaChicaYGastos
{
    partial class frmNuevoEgreso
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
            this.label6 = new System.Windows.Forms.Label();
            this.txtNota = new System.Windows.Forms.TextBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbTipoGasto = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnAgregarTipoEgreso = new System.Windows.Forms.Button();
            this.cmbSubcategoria = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAgregarSubCategoria = new System.Windows.Forms.Button();
            this.btnAgregarCategoria = new System.Windows.Forms.Button();
            this.txtMonto = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(280, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(33, 13);
            this.label6.TabIndex = 49;
            this.label6.Text = "Nota:";
            // 
            // txtNota
            // 
            this.txtNota.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNota.Location = new System.Drawing.Point(283, 35);
            this.txtNota.Multiline = true;
            this.txtNota.Name = "txtNota";
            this.txtNota.Size = new System.Drawing.Size(209, 178);
            this.txtNota.TabIndex = 1;
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Location = new System.Drawing.Point(375, 219);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(84, 36);
            this.btnCancelar.TabIndex = 3;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnAceptar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAceptar.Location = new System.Drawing.Point(283, 219);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(86, 36);
            this.btnAceptar.TabIndex = 2;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 182);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 42;
            this.label1.Text = "Monto $:";
            // 
            // cmbTipoGasto
            // 
            this.cmbTipoGasto.DisplayMember = "Nombre";
            this.cmbTipoGasto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoGasto.FormattingEnabled = true;
            this.cmbTipoGasto.Location = new System.Drawing.Point(12, 140);
            this.cmbTipoGasto.Name = "cmbTipoGasto";
            this.cmbTipoGasto.Size = new System.Drawing.Size(234, 21);
            this.cmbTipoGasto.TabIndex = 41;
            this.cmbTipoGasto.TabStop = false;
            this.cmbTipoGasto.ValueMember = "Id";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 124);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(31, 13);
            this.label5.TabIndex = 40;
            this.label5.Text = "Tipo:";
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // btnAgregarTipoEgreso
            // 
            this.btnAgregarTipoEgreso.Image = global::VenetoDigital.UI.Properties.Resources._205;
            this.btnAgregarTipoEgreso.Location = new System.Drawing.Point(252, 138);
            this.btnAgregarTipoEgreso.Name = "btnAgregarTipoEgreso";
            this.btnAgregarTipoEgreso.Size = new System.Drawing.Size(23, 23);
            this.btnAgregarTipoEgreso.TabIndex = 51;
            this.btnAgregarTipoEgreso.TabStop = false;
            this.btnAgregarTipoEgreso.UseVisualStyleBackColor = true;
            this.btnAgregarTipoEgreso.Click += new System.EventHandler(this.btnAgregarTipoEgreso_Click);
            // 
            // cmbSubcategoria
            // 
            this.cmbSubcategoria.DisplayMember = "Nombre";
            this.cmbSubcategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubcategoria.FormattingEnabled = true;
            this.cmbSubcategoria.Location = new System.Drawing.Point(12, 87);
            this.cmbSubcategoria.Name = "cmbSubcategoria";
            this.cmbSubcategoria.Size = new System.Drawing.Size(234, 21);
            this.cmbSubcategoria.TabIndex = 53;
            this.cmbSubcategoria.TabStop = false;
            this.cmbSubcategoria.ValueMember = "Id";
            this.cmbSubcategoria.SelectedValueChanged += new System.EventHandler(this.cmbSubcategoria_SelectedValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 13);
            this.label2.TabIndex = 52;
            this.label2.Text = "Subcategoria:";
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.DisplayMember = "Nombre";
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(12, 35);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(234, 21);
            this.cmbCategoria.TabIndex = 55;
            this.cmbCategoria.TabStop = false;
            this.cmbCategoria.ValueMember = "Id";
            this.cmbCategoria.SelectedValueChanged += new System.EventHandler(this.cmbCategoria_SelectedValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 54;
            this.label3.Text = "Categoria:";
            // 
            // btnAgregarSubCategoria
            // 
            this.btnAgregarSubCategoria.Image = global::VenetoDigital.UI.Properties.Resources._205;
            this.btnAgregarSubCategoria.Location = new System.Drawing.Point(252, 85);
            this.btnAgregarSubCategoria.Name = "btnAgregarSubCategoria";
            this.btnAgregarSubCategoria.Size = new System.Drawing.Size(23, 23);
            this.btnAgregarSubCategoria.TabIndex = 56;
            this.btnAgregarSubCategoria.TabStop = false;
            this.btnAgregarSubCategoria.UseVisualStyleBackColor = true;
            this.btnAgregarSubCategoria.Click += new System.EventHandler(this.btnAgregarSubCategoria_Click);
            // 
            // btnAgregarCategoria
            // 
            this.btnAgregarCategoria.Image = global::VenetoDigital.UI.Properties.Resources._205;
            this.btnAgregarCategoria.Location = new System.Drawing.Point(252, 33);
            this.btnAgregarCategoria.Name = "btnAgregarCategoria";
            this.btnAgregarCategoria.Size = new System.Drawing.Size(23, 23);
            this.btnAgregarCategoria.TabIndex = 57;
            this.btnAgregarCategoria.TabStop = false;
            this.btnAgregarCategoria.UseVisualStyleBackColor = true;
            this.btnAgregarCategoria.Click += new System.EventHandler(this.btnAgregarCategoria_Click);
            // 
            // txtMonto
            // 
            this.txtMonto.Location = new System.Drawing.Point(15, 198);
            this.txtMonto.MaxLength = 6;
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.Size = new System.Drawing.Size(100, 20);
            this.txtMonto.TabIndex = 0;
            this.txtMonto.Validating += new System.ComponentModel.CancelEventHandler(this.txtMonto_Validating);
            // 
            // frmNuevoEgreso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 261);
            this.ControlBox = false;
            this.Controls.Add(this.btnAgregarCategoria);
            this.Controls.Add(this.btnAgregarSubCategoria);
            this.Controls.Add(this.cmbCategoria);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbSubcategoria);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnAgregarTipoEgreso);
            this.Controls.Add(this.txtMonto);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtNota);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbTipoGasto);
            this.Controls.Add(this.label5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.KeyPreview = true;
            this.Name = "frmNuevoEgreso";
            this.ShowIcon = false;
            this.Text = "Nuevo Egreso";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmNuevoEgreso_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtNota;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbTipoGasto;
        private System.Windows.Forms.Label label5;
        private ControlesVD.TextBoxStandardDecimals txtMonto;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.Button btnAgregarTipoEgreso;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbSubcategoria;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAgregarCategoria;
        private System.Windows.Forms.Button btnAgregarSubCategoria;
    }
}