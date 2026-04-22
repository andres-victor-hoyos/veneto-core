using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VenetoDigital.UI.ControlesVD
{
    public class GrillaStandard : System.Windows.Forms.DataGridView
    {
        public GrillaStandard()
        {
            DataGridViewCellStyle Alterna = new DataGridViewCellStyle();
            Alterna.BackColor = Color.White;
            Alterna.ForeColor = Color.Black;
            Alterna.SelectionBackColor = Color.Black;
            Alterna.SelectionForeColor = Color.White;
            this.AlternatingRowsDefaultCellStyle = Alterna;

            DataGridViewCellStyle Default = new DataGridViewCellStyle();
            // Default.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            Default.BackColor = Color.LightGray;
            Default.ForeColor = Color.Black;
            //Default.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            Default.SelectionBackColor = Color.Black;
            Default.SelectionForeColor = Color.White;
            //Default.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DefaultCellStyle = Default;

            this.AllowUserToAddRows = false;
            this.AllowUserToDeleteRows = false;
            //this.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Location = new System.Drawing.Point(3, 3);
            this.MultiSelect = false;
            this.Name = "dtgListado";
            this.ReadOnly = true;
            this.RowTemplate.Height = 20;
            this.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Size = new System.Drawing.Size(933, 362);
            this.TabIndex = 0;
            this.RowHeadersVisible = false;
            this.AllowUserToResizeRows = false;

            // this.DefaultCellStyle.SelectionBackColor = Color.LightGray;
            //  this.DefaultCellStyle.SelectionForeColor = Color.Black;



        }

        //EVITA QUE AL PRECIONAR LA TECLA ENTER SOBRE UNA FILA SALTE A LA FILA DE ABAJO
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                int col = this.CurrentCell.ColumnIndex;
                int row = this.CurrentCell.RowIndex;
                this.CurrentCell = this[col, row];
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        //EVITA QUE AL PRECIONAR LA TECLA ENTER SOBRE UNA FILA SALTE A LA FILA DE ABAJO
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (this.Rows.Count != 0)
            {
                if (e.KeyData == Keys.Enter)
                {

                    int col = this.CurrentCell.ColumnIndex;
                    int row = this.CurrentCell.RowIndex;
                    this.CurrentCell = this[col, row];
                    e.Handled = true;
                }
                base.OnKeyDown(e);
            }
        }

        protected override void OnRowEnter(DataGridViewCellEventArgs e)
        {
            this.DefaultCellStyle.SelectionBackColor = Color.Black;
            this.DefaultCellStyle.SelectionForeColor = Color.White;
            this.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.Black;
            this.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
            base.OnRowEnter(e);
        }
        
        protected override void OnRowLeave(DataGridViewCellEventArgs e)
        {
            this.DefaultCellStyle.SelectionBackColor = Color.LightGray;
            this.DefaultCellStyle.SelectionForeColor = Color.Black;
            this.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.White;
            this.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;

            base.OnRowLeave(e);
        }


    }

}
