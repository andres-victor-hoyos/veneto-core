namespace VenetoDigital.UI.Clientes
{
    partial class frmNewDomicilio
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
            this.cmbCalles = new System.Windows.Forms.ComboBox();
            this.lblEtiqueta = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbBarrio = new System.Windows.Forms.ComboBox();
            this.cmbSubZona = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.txtDepartamento = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.txtTorre = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.txtNumero = new VenetoDigital.UI.ControlesVD.TextBoxStandardOnlyNumbers();
            this.txtPiso = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbCalles
            // 
            this.cmbCalles.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCalles.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCalles.DisplayMember = "Nombre";
            this.cmbCalles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCalles.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbCalles.Location = new System.Drawing.Point(75, 65);
            this.cmbCalles.Name = "cmbCalles";
            this.cmbCalles.Size = new System.Drawing.Size(218, 21);
            this.cmbCalles.TabIndex = 0;
            this.cmbCalles.TabStop = false;
            this.cmbCalles.ValueMember = "Id";
            // 
            // lblEtiqueta
            // 
            this.lblEtiqueta.AutoSize = true;
            this.lblEtiqueta.Location = new System.Drawing.Point(20, 97);
            this.lblEtiqueta.Name = "lblEtiqueta";
            this.lblEtiqueta.Size = new System.Drawing.Size(47, 13);
            this.lblEtiqueta.TabIndex = 1;
            this.lblEtiqueta.Text = "Numero:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(368, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Piso:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(321, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Departamento:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(363, 69);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Torre:";
            // 
            // cmbBarrio
            // 
            this.cmbBarrio.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBarrio.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBarrio.DisplayMember = "Nombre";
            this.cmbBarrio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBarrio.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbBarrio.Location = new System.Drawing.Point(75, 7);
            this.cmbBarrio.Name = "cmbBarrio";
            this.cmbBarrio.Size = new System.Drawing.Size(216, 21);
            this.cmbBarrio.TabIndex = 7;
            this.cmbBarrio.TabStop = false;
            this.cmbBarrio.ValueMember = "Id";
            // 
            // cmbSubZona
            // 
            this.cmbSubZona.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSubZona.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSubZona.DisplayMember = "Nombre";
            this.cmbSubZona.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubZona.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbSubZona.Location = new System.Drawing.Point(75, 37);
            this.cmbSubZona.Name = "cmbSubZona";
            this.cmbSubZona.Size = new System.Drawing.Size(216, 21);
            this.cmbSubZona.TabIndex = 10;
            this.cmbSubZona.TabStop = false;
            this.cmbSubZona.ValueMember = "Id";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(34, 69);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(33, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Calle:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Barrio:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 41);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "SubZona:";
            // 
            // btnCancelar
            // 
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancelar.Location = new System.Drawing.Point(440, 109);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 3;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAceptar.Location = new System.Drawing.Point(359, 109);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(75, 23);
            this.btnAceptar.TabIndex = 2;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // txtDepartamento
            // 
            this.txtDepartamento.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDepartamento.Location = new System.Drawing.Point(404, 7);
            this.txtDepartamento.MaxLength = 10;
            this.txtDepartamento.Name = "txtDepartamento";
            this.txtDepartamento.Size = new System.Drawing.Size(112, 20);
            this.txtDepartamento.TabIndex = 1;
            // 
            // txtTorre
            // 
            this.txtTorre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTorre.Location = new System.Drawing.Point(404, 65);
            this.txtTorre.MaxLength = 5;
            this.txtTorre.Name = "txtTorre";
            this.txtTorre.Size = new System.Drawing.Size(112, 20);
            this.txtTorre.TabIndex = 19;
            this.txtTorre.TabStop = false;
            // 
            // txtNumero
            // 
            this.txtNumero.Location = new System.Drawing.Point(75, 93);
            this.txtNumero.MaxLength = 5;
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(100, 20);
            this.txtNumero.TabIndex = 0;
            // 
            // txtPiso
            // 
            this.txtPiso.Location = new System.Drawing.Point(404, 37);
            this.txtPiso.MaxLength = 5;
            this.txtPiso.Name = "txtPiso";
            this.txtPiso.Size = new System.Drawing.Size(112, 20);
            this.txtPiso.TabIndex = 99;
            // 
            // frmNewDomicilio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(522, 138);
            this.ControlBox = false;
            this.Controls.Add(this.txtPiso);
            this.Controls.Add(this.txtNumero);
            this.Controls.Add(this.txtTorre);
            this.Controls.Add(this.txtDepartamento);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmbSubZona);
            this.Controls.Add(this.cmbBarrio);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblEtiqueta);
            this.Controls.Add(this.cmbCalles);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmNewDomicilio";
            this.ShowIcon = false;
            this.Text = "Domicilio Alternativo";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbCalles;
        private System.Windows.Forms.Label lblEtiqueta;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbBarrio;
        private System.Windows.Forms.ComboBox cmbSubZona;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private VenetoDigital.UI.ControlesVD.TextBoxStandard txtDepartamento;
        private VenetoDigital.UI.ControlesVD.TextBoxStandard txtTorre;
        private ControlesVD.TextBoxStandardOnlyNumbers txtNumero;
        private System.Windows.Forms.TextBox txtPiso;
    }
}