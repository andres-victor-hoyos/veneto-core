namespace VenetoDigital.UI.Moviles
{
    partial class frm_F12_MediosdePago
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
            this.cblMediosdePago = new System.Windows.Forms.CheckedListBox();
            this.cblRechazos = new System.Windows.Forms.CheckedListBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cblMediosdePago
            // 
            this.cblMediosdePago.CheckOnClick = true;
            this.cblMediosdePago.FormattingEnabled = true;
            this.cblMediosdePago.Location = new System.Drawing.Point(12, 12);
            this.cblMediosdePago.Name = "cblMediosdePago";
            this.cblMediosdePago.Size = new System.Drawing.Size(219, 319);
            this.cblMediosdePago.TabIndex = 0;
            this.cblMediosdePago.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.cblMediosdePago_ItemCheck);
            this.cblMediosdePago.SelectedIndexChanged += new System.EventHandler(this.cblMediosdePago_SelectedIndexChanged);
            // 
            // cblRechazos
            // 
            this.cblRechazos.CheckOnClick = true;
            this.cblRechazos.FormattingEnabled = true;
            this.cblRechazos.Location = new System.Drawing.Point(237, 12);
            this.cblRechazos.Name = "cblRechazos";
            this.cblRechazos.Size = new System.Drawing.Size(219, 319);
            this.cblRechazos.TabIndex = 1;
            this.cblRechazos.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.cblRechazos_ItemCheck);
            this.cblRechazos.SelectedIndexChanged += new System.EventHandler(this.cblRechazos_SelectedIndexChanged);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(375, 337);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(81, 30);
            this.btnAceptar.TabIndex = 2;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(288, 337);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(81, 30);
            this.btnCancelar.TabIndex = 3;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // frm_F12_MediosdePago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(470, 379);
            this.ControlBox = false;
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.cblRechazos);
            this.Controls.Add(this.cblMediosdePago);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_F12_MediosdePago";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Delivery";
            this.Load += new System.EventHandler(this.frm_F12_MediosdePago_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_F12_MediosdePago_KeyDown);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.CheckedListBox cblMediosdePago;
        private System.Windows.Forms.CheckedListBox cblRechazos;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
    }
}