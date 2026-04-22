namespace VenetoDigital.UI.CajaChicaYGastos
{
    partial class frmCambiarMontoInicial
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
            this.btnAceptar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxStandardDecimals1 = new VenetoDigital.UI.ControlesVD.TextBoxStandardDecimals();
            this.SuspendLayout();
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(255, 122);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(102, 23);
            this.btnAceptar.TabIndex = 0;
            this.btnAceptar.TabStop = false;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Monto Inicial";
            // 
            // textBoxStandardDecimals1
            // 
            this.textBoxStandardDecimals1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxStandardDecimals1.Location = new System.Drawing.Point(131, 38);
            this.textBoxStandardDecimals1.MaxLength = 5;
            this.textBoxStandardDecimals1.Name = "textBoxStandardDecimals1";
            this.textBoxStandardDecimals1.Size = new System.Drawing.Size(125, 22);
            this.textBoxStandardDecimals1.TabIndex = 0;
            this.textBoxStandardDecimals1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxStandardDecimals1_KeyDown);
            // 
            // frmNuevaCaja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(365, 153);
            this.ControlBox = false;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxStandardDecimals1);
            this.Controls.Add(this.btnAceptar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "frmNuevaCaja";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Nueva Caja";
            this.Load += new System.EventHandler(this.frmNuevaCaja_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAceptar;
        private ControlesVD.TextBoxStandardDecimals textBoxStandardDecimals1;
        private System.Windows.Forms.Label label1;
    }
}