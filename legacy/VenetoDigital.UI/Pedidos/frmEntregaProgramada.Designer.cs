namespace VenetoDigital.UI.Pedidos
{
    partial class frmEntregaProgramada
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
            System.Windows.Forms.Label adelantoLabel;
            System.Windows.Forms.Label fechaEntregaLabel;
            System.Windows.Forms.Label fechaHoraAvisoLabel;
            this.gpbPanel = new System.Windows.Forms.GroupBox();
            this.chkMantenerPrecio = new System.Windows.Forms.CheckBox();
            this.adelantoTextBox = new System.Windows.Forms.TextBox();
            this.deshabilitarAdvertenciaCheckBox = new System.Windows.Forms.CheckBox();
            this.fechaEntregaDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.fechaHoraAvisoDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.pagadoCheckBox = new System.Windows.Forms.CheckBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.chBoxhabilitarProgramacion = new System.Windows.Forms.CheckBox();
            adelantoLabel = new System.Windows.Forms.Label();
            fechaEntregaLabel = new System.Windows.Forms.Label();
            fechaHoraAvisoLabel = new System.Windows.Forms.Label();
            this.gpbPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // adelantoLabel
            // 
            adelantoLabel.AutoSize = true;
            adelantoLabel.Location = new System.Drawing.Point(349, 70);
            adelantoLabel.Name = "adelantoLabel";
            adelantoLabel.Size = new System.Drawing.Size(49, 13);
            adelantoLabel.TabIndex = 0;
            adelantoLabel.Text = "Adelanto";
            // 
            // fechaEntregaLabel
            // 
            fechaEntregaLabel.AutoSize = true;
            fechaEntregaLabel.Location = new System.Drawing.Point(10, 30);
            fechaEntregaLabel.Name = "fechaEntregaLabel";
            fechaEntregaLabel.Size = new System.Drawing.Size(80, 13);
            fechaEntregaLabel.TabIndex = 4;
            fechaEntregaLabel.Text = "Fecha Entrega:";
            // 
            // fechaHoraAvisoLabel
            // 
            fechaHoraAvisoLabel.AutoSize = true;
            fechaHoraAvisoLabel.Location = new System.Drawing.Point(10, 54);
            fechaHoraAvisoLabel.Name = "fechaHoraAvisoLabel";
            fechaHoraAvisoLabel.Size = new System.Drawing.Size(95, 13);
            fechaHoraAvisoLabel.TabIndex = 6;
            fechaHoraAvisoLabel.Text = "Fecha Hora Aviso:";
            // 
            // gpbPanel
            // 
            this.gpbPanel.Controls.Add(this.chkMantenerPrecio);
            this.gpbPanel.Controls.Add(adelantoLabel);
            this.gpbPanel.Controls.Add(this.adelantoTextBox);
            this.gpbPanel.Controls.Add(this.deshabilitarAdvertenciaCheckBox);
            this.gpbPanel.Controls.Add(fechaEntregaLabel);
            this.gpbPanel.Controls.Add(this.fechaEntregaDateTimePicker);
            this.gpbPanel.Controls.Add(fechaHoraAvisoLabel);
            this.gpbPanel.Controls.Add(this.fechaHoraAvisoDateTimePicker);
            this.gpbPanel.Controls.Add(this.pagadoCheckBox);
            this.gpbPanel.Enabled = false;
            this.gpbPanel.Location = new System.Drawing.Point(12, 12);
            this.gpbPanel.Name = "gpbPanel";
            this.gpbPanel.Size = new System.Drawing.Size(499, 132);
            this.gpbPanel.TabIndex = 13;
            this.gpbPanel.TabStop = false;
            this.gpbPanel.Text = "Entrega Programada";
            // 
            // chkMantenerPrecio
            // 
            this.chkMantenerPrecio.AutoSize = true;
            this.chkMantenerPrecio.Location = new System.Drawing.Point(368, 44);
            this.chkMantenerPrecio.Name = "chkMantenerPrecio";
            this.chkMantenerPrecio.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkMantenerPrecio.Size = new System.Drawing.Size(104, 17);
            this.chkMantenerPrecio.TabIndex = 18;
            this.chkMantenerPrecio.TabStop = false;
            this.chkMantenerPrecio.Text = "Mantener Precio";
            this.chkMantenerPrecio.UseVisualStyleBackColor = true;
            this.chkMantenerPrecio.Click += new System.EventHandler(this.chkMantenerPrecio_Click);
            // 
            // adelantoTextBox
            // 
            this.adelantoTextBox.Enabled = false;
            this.adelantoTextBox.Location = new System.Drawing.Point(404, 66);
            this.adelantoTextBox.Name = "adelantoTextBox";
            this.adelantoTextBox.Size = new System.Drawing.Size(71, 20);
            this.adelantoTextBox.TabIndex = 1;
            this.adelantoTextBox.TabStop = false;
            // 
            // deshabilitarAdvertenciaCheckBox
            // 
            this.deshabilitarAdvertenciaCheckBox.AutoSize = true;
            this.deshabilitarAdvertenciaCheckBox.Location = new System.Drawing.Point(334, 93);
            this.deshabilitarAdvertenciaCheckBox.Name = "deshabilitarAdvertenciaCheckBox";
            this.deshabilitarAdvertenciaCheckBox.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.deshabilitarAdvertenciaCheckBox.Size = new System.Drawing.Size(141, 17);
            this.deshabilitarAdvertenciaCheckBox.TabIndex = 3;
            this.deshabilitarAdvertenciaCheckBox.TabStop = false;
            this.deshabilitarAdvertenciaCheckBox.Text = "Deshabilitar Advertencia";
            this.deshabilitarAdvertenciaCheckBox.UseVisualStyleBackColor = true;
            // 
            // fechaEntregaDateTimePicker
            // 
            this.fechaEntregaDateTimePicker.CustomFormat = "dd/MM/yyyy HH:mm";
            this.fechaEntregaDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fechaEntregaDateTimePicker.Location = new System.Drawing.Point(111, 26);
            this.fechaEntregaDateTimePicker.Name = "fechaEntregaDateTimePicker";
            this.fechaEntregaDateTimePicker.Size = new System.Drawing.Size(158, 20);
            this.fechaEntregaDateTimePicker.TabIndex = 5;
            this.fechaEntregaDateTimePicker.TabStop = false;
            // 
            // fechaHoraAvisoDateTimePicker
            // 
            this.fechaHoraAvisoDateTimePicker.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.fechaHoraAvisoDateTimePicker.CalendarTitleForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.fechaHoraAvisoDateTimePicker.CustomFormat = "dd/MM/yyyy HH:mm";
            this.fechaHoraAvisoDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fechaHoraAvisoDateTimePicker.Location = new System.Drawing.Point(111, 50);
            this.fechaHoraAvisoDateTimePicker.Name = "fechaHoraAvisoDateTimePicker";
            this.fechaHoraAvisoDateTimePicker.Size = new System.Drawing.Size(158, 20);
            this.fechaHoraAvisoDateTimePicker.TabIndex = 7;
            this.fechaHoraAvisoDateTimePicker.TabStop = false;
            // 
            // pagadoCheckBox
            // 
            this.pagadoCheckBox.AutoSize = true;
            this.pagadoCheckBox.Location = new System.Drawing.Point(409, 21);
            this.pagadoCheckBox.Name = "pagadoCheckBox";
            this.pagadoCheckBox.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.pagadoCheckBox.Size = new System.Drawing.Size(63, 17);
            this.pagadoCheckBox.TabIndex = 17;
            this.pagadoCheckBox.TabStop = false;
            this.pagadoCheckBox.Text = "Pagado";
            this.pagadoCheckBox.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Location = new System.Drawing.Point(288, 171);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(106, 23);
            this.btnCancelar.TabIndex = 17;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAceptar.Location = new System.Drawing.Point(405, 171);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(106, 23);
            this.btnAceptar.TabIndex = 16;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // chBoxhabilitarProgramacion
            // 
            this.chBoxhabilitarProgramacion.AutoSize = true;
            this.chBoxhabilitarProgramacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chBoxhabilitarProgramacion.Location = new System.Drawing.Point(25, 171);
            this.chBoxhabilitarProgramacion.Name = "chBoxhabilitarProgramacion";
            this.chBoxhabilitarProgramacion.Size = new System.Drawing.Size(187, 20);
            this.chBoxhabilitarProgramacion.TabIndex = 18;
            this.chBoxhabilitarProgramacion.Text = "Habilitar Programacion";
            this.chBoxhabilitarProgramacion.UseVisualStyleBackColor = true;
            this.chBoxhabilitarProgramacion.CheckedChanged += new System.EventHandler(this.chBoxhabilitarProgramacion_CheckedChanged);
            // 
            // frmEntregaProgramada
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(536, 208);
            this.ControlBox = false;
            this.Controls.Add(this.chBoxhabilitarProgramacion);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.gpbPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.KeyPreview = true;
            this.Name = "frmEntregaProgramada";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Entrega Programada";
            this.Load += new System.EventHandler(this.frmEntregaProgramada_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmEntregaProgramada_KeyDown);
            this.gpbPanel.ResumeLayout(false);
            this.gpbPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gpbPanel;
        private System.Windows.Forms.CheckBox chkMantenerPrecio;
        private System.Windows.Forms.TextBox adelantoTextBox;
        private System.Windows.Forms.CheckBox deshabilitarAdvertenciaCheckBox;
        private System.Windows.Forms.DateTimePicker fechaEntregaDateTimePicker;
        private System.Windows.Forms.DateTimePicker fechaHoraAvisoDateTimePicker;
        private System.Windows.Forms.CheckBox pagadoCheckBox;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.CheckBox chBoxhabilitarProgramacion;
    }
}