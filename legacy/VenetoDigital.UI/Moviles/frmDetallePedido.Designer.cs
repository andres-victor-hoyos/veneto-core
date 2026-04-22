namespace VenetoDigital.UI.Moviles
{
    partial class frmDetallePedido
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
            this.txtItemsPedido = new VenetoDigital.UI.ControlesVD.TextBoxStandard();
            this.SuspendLayout();
            // 
            // txtItemsPedido
            // 
            this.txtItemsPedido.BackColor = System.Drawing.Color.White;
            this.txtItemsPedido.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemsPedido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtItemsPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemsPedido.Location = new System.Drawing.Point(0, 0);
            this.txtItemsPedido.Multiline = true;
            this.txtItemsPedido.Name = "txtItemsPedido";
            this.txtItemsPedido.ReadOnly = true;
            this.txtItemsPedido.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtItemsPedido.Size = new System.Drawing.Size(557, 379);
            this.txtItemsPedido.TabIndex = 18;
            this.txtItemsPedido.TabStop = false;
            // 
            // frmDetallePedido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(557, 379);
            this.ControlBox = false;
            this.Controls.Add(this.txtItemsPedido);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Name = "frmDetallePedido";
            this.Text = "Detalle Pedido";
            this.Load += new System.EventHandler(this.frmDetallePedido_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmDetallePedido_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ControlesVD.TextBoxStandard txtItemsPedido;
    }
}