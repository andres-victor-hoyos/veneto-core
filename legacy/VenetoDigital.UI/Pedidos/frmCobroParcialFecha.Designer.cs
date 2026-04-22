namespace VenetoDigital.UI.Pedidos
{
    partial class frmCobroParcialFecha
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtFehaHoraCobro = new System.Windows.Forms.DateTimePicker();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lblMostrarFecha = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblMostrarFecha);
            this.groupBox1.Controls.Add(this.lbl1);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dtFehaHoraCobro);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(353, 104);
            this.groupBox1.TabIndex = 24;
            this.groupBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 22;
            this.label1.Text = "Fecha/Hora Cobro";
            // 
            // dtFehaHoraCobro
            // 
            this.dtFehaHoraCobro.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtFehaHoraCobro.Location = new System.Drawing.Point(137, 19);
            this.dtFehaHoraCobro.Name = "dtFehaHoraCobro";
            this.dtFehaHoraCobro.Size = new System.Drawing.Size(107, 20);
            this.dtFehaHoraCobro.TabIndex = 21;
            this.dtFehaHoraCobro.ValueChanged += new System.EventHandler(this.dtFehaHoraCobro_ValueChanged);
            // 
            // lbl1
            // 
            this.lbl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.Location = new System.Drawing.Point(26, 57);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(197, 23);
            this.lbl1.TabIndex = 23;
            this.lbl1.Text = "Fecha/Hora Seleccionada:";
            // 
            // lblMostrarFecha
            // 
            this.lblMostrarFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMostrarFecha.Location = new System.Drawing.Point(26, 78);
            this.lblMostrarFecha.Name = "lblMostrarFecha";
            this.lblMostrarFecha.Size = new System.Drawing.Size(197, 23);
            this.lblMostrarFecha.TabIndex = 24;
            this.lblMostrarFecha.Text = "####";
            // 
            // frmCobroParcialFecha
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(371, 128);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Name = "frmCobroParcialFecha";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Fecha/Hora";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCobroParcialFecha_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dtFehaHoraCobro;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblMostrarFecha;
        private System.Windows.Forms.Label lbl1;
    }
}