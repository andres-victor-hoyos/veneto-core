namespace VenetoDigital.UI.Maps
{
    partial class frmMapsV8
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMapsV8));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SearchTbx = new System.Windows.Forms.TextBox();
            this.SearchBtn = new System.Windows.Forms.Button();
            this.MyWebBrowser = new System.Windows.Forms.WebBrowser();
            this.MapZoomLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.MapCenterLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.MyWebBrowser);
            this.splitContainer1.Size = new System.Drawing.Size(849, 603);
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.MapZoomLabel);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.MapCenterLabel);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.SearchTbx);
            this.panel1.Controls.Add(this.SearchBtn);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(849, 50);
            this.panel1.TabIndex = 0;
            // 
            // SearchTbx
            // 
            this.SearchTbx.Location = new System.Drawing.Point(9, 10);
            this.SearchTbx.Margin = new System.Windows.Forms.Padding(2);
            this.SearchTbx.Name = "SearchTbx";
            this.SearchTbx.Size = new System.Drawing.Size(338, 20);
            this.SearchTbx.TabIndex = 0;
            this.SearchTbx.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SearchTbx_KeyDown);
            // 
            // SearchBtn
            // 
            this.SearchBtn.Location = new System.Drawing.Point(351, 6);
            this.SearchBtn.Margin = new System.Windows.Forms.Padding(2);
            this.SearchBtn.Name = "SearchBtn";
            this.SearchBtn.Size = new System.Drawing.Size(56, 25);
            this.SearchBtn.TabIndex = 0;
            this.SearchBtn.Text = "Buscar";
            this.SearchBtn.UseVisualStyleBackColor = true;
            this.SearchBtn.Click += new System.EventHandler(this.SearchBtn_Click);
            // 
            // MyWebBrowser
            // 
            this.MyWebBrowser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MyWebBrowser.Location = new System.Drawing.Point(0, 0);
            this.MyWebBrowser.Margin = new System.Windows.Forms.Padding(2);
            this.MyWebBrowser.MinimumSize = new System.Drawing.Size(15, 16);
            this.MyWebBrowser.Name = "MyWebBrowser";
            this.MyWebBrowser.Size = new System.Drawing.Size(849, 550);
            this.MyWebBrowser.TabIndex = 1;
            // 
            // MapZoomLabel
            // 
            this.MapZoomLabel.AutoSize = true;
            this.MapZoomLabel.Location = new System.Drawing.Point(782, 12);
            this.MapZoomLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.MapZoomLabel.Name = "MapZoomLabel";
            this.MapZoomLabel.Size = new System.Drawing.Size(35, 13);
            this.MapZoomLabel.TabIndex = 4;
            this.MapZoomLabel.Text = "label4";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(718, 12);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Map Zoom:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(527, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Map Center:";
            // 
            // MapCenterLabel
            // 
            this.MapCenterLabel.AutoSize = true;
            this.MapCenterLabel.Location = new System.Drawing.Point(596, 12);
            this.MapCenterLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.MapCenterLabel.Name = "MapCenterLabel";
            this.MapCenterLabel.Size = new System.Drawing.Size(35, 13);
            this.MapCenterLabel.TabIndex = 3;
            this.MapCenterLabel.Text = "label2";
            // 
            // frmMapsV8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(849, 603);
            this.Controls.Add(this.splitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmMapsV8";
            this.Text = "Buscar Dirección";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.WebBrowser MyWebBrowser;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox SearchTbx;
        private System.Windows.Forms.Button SearchBtn;
        private System.Windows.Forms.Label MapZoomLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label MapCenterLabel;
        private System.Windows.Forms.Label label1;
    }
}

