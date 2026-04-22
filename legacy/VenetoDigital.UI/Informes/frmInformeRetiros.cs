using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VenetoDigital.Busines;
using VenetoDigital.EF;
using VenetoDigital.UI.Deposito;

namespace VenetoDigital.UI.Informes
{
    public partial class frmInformeRetiros : Form
    {
        RetiroBiz retiroBiz;
        int idPersona;
        PersonaBiz personaBiz;

        public frmInformeRetiros()
        {
            InitializeComponent();
            dtgListado.AutoGenerateColumns = false;
            retiroBiz = new RetiroBiz();
            personaBiz = new PersonaBiz();
        }

        private void frmConsultaRetiros_Load(object sender, EventArgs e)
        {
            btnImprimir.Visible = Global.Perfil == Perfil.Administrador || Global.Perfil == Perfil.Auditor;
            dtpFechaDesde.Value = DateTime.Now.AddMonths(-1);
            cmbPersona.SelectedIndex = 0;
        }

        private void Listar()
        {
            Cursor.Current = Cursors.WaitCursor;
            DateTime fechaDesde = dtpFechaDesde.Value;
            DateTime fechaHasta = dtpFechaHasta.Value;
            string Tipopersona = cmbPersona.SelectedItem.ToString();

            if (idPersona == 0)
            {
                List<PedidoItem> items = retiroBiz.GetAllRetirosItemsByFilter(fechaDesde, fechaHasta, Tipopersona, txtBusqueda.Text).ToList();

                var retiros = from r in items
                              select new
                              {
                                  _Id = r.Id,
                                  _Concepto = r.Pedido.Retiro.Concepto,
                                  _Fecha = r.Pedido.Retiro.Fecha,
                                  _Retiro = r.Pedido.Retiro.Retira.GetInformacionGral(),
                                  _Autoriza = r.Pedido.Retiro.Autoriza.GetInformacionGral(),
                                  Importe = r.PrecioUnitario.ToString("C2"),
                                  Cantidad = r.Cantidad,
                                  Item = r.Producto.ToString()
                              };

                if (retiros.Count() > 0)
                    dtgListado.DataSource = retiros.ToList();
                else
                    dtgListado.DataSource = null;


                lblTotal.Text = "TOTAL: " + items.Sum(o => o.Pedido.PrecioTotal).ToString("C2");
            }
            else
            {
                List<PedidoItem> items = retiroBiz.GetAllRetirosItemsByFilter(fechaDesde, fechaHasta, idPersona).ToList();

                var retiros = from r in items
                              select new
                              {
                                  _Id = r.Id,
                                  _Concepto = r.Pedido.Retiro.Concepto,
                                  _Fecha = r.Pedido.Retiro.Fecha,
                                  _Retiro = r.Pedido.Retiro.Retira.GetInformacionGral(),
                                  _Autoriza = r.Pedido.Retiro.Autoriza.GetInformacionGral(),
                                  Importe = r.PrecioUnitario.ToString("C2"),
                                  Cantidad = r.Cantidad,
                                  Item = r.Producto.ToString()
                              };

                if (retiros.Count() > 0)
                    dtgListado.DataSource = retiros.ToList();
                else
                    dtgListado.DataSource = null;


                lblTotal.Text = "TOTAL: " + items.Sum(o => o.Pedido.PrecioTotal).ToString("C2");

            }
            Cursor.Current = Cursors.Default;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Listar();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            DataTable tablaImpresion = new DataTable();
            tablaImpresion.Columns.Add(new DataColumn("Concepto", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Fecha", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Autoriza", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Retira", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Item", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Cantidad", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Importe", Type.GetType("System.String")));

            foreach (DataGridViewRow rw in dtgListado.Rows)
            {
                DataRow dr = tablaImpresion.NewRow();
                dr["Concepto"] = rw.Cells["_Concepto"].Value.ToString();
                dr["Fecha"] = rw.Cells["_Fecha"].Value.ToString();
                dr["Retira"] = rw.Cells["_Retiro"].Value;
                dr["Autoriza"] = rw.Cells["_Autoriza"].Value;
                dr["Item"] = rw.Cells["Item"].Value;
                dr["Cantidad"] = rw.Cells["Cantidad"].Value;
                dr["Importe"] = rw.Cells["Importe"].Value;

                tablaImpresion.Rows.Add(dr);
            }

            Reportes.Reportes.InformesRetiros(tablaImpresion);           

            Cursor.Current = Cursors.Default;
        }

        private void txtBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    Listar();
                    break;
            }
        }

        private void frmInformeRetiros_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F8:
                    MostrarBuscadordePersonas();
                    break;
            }
        }

        private void MostrarBuscadordePersonas()
        {
            TipoPersona.Tipo tipo = TipoPersona.Tipo.Todos;
            if (cmbPersona.SelectedItem.ToString() == "Movil")
                tipo = TipoPersona.Tipo.Movil;
            else if (cmbPersona.SelectedItem.ToString() == "Cliente")
                tipo = TipoPersona.Tipo.Cliente;
            else if (cmbPersona.SelectedItem.ToString() == "Usuario")
                tipo = TipoPersona.Tipo.Usuario;

            if (tipo != TipoPersona.Tipo.Todos)
            {
                frmRetiroBusqueda frm = new frmRetiroBusqueda(tipo);
                if (frm.ShowDialog(out idPersona) == System.Windows.Forms.DialogResult.OK)
                {
                    CargarDatosBusqueda(idPersona);
                    Listar();
                }
                else
                    idPersona = 0;
            }
            else
            {
                MessageBox.Show("Seleccione un tipo de persona", "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CargarDatosBusqueda(int idPersona)
        {
            Persona p = personaBiz.GetPersonaById(idPersona);
            txtBusqueda.Text = p.Nombre + " " + p.Apellido;
        }

        private void btnBuscarPersona_Click(object sender, EventArgs e)
        {
            MostrarBuscadordePersonas();
        }

        private void cmbPersona_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtBusqueda.Text = string.Empty;
            idPersona = 0;
        }

        private void txtBusqueda_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (idPersona > 0)
            {
                txtBusqueda.Text = string.Empty;
                idPersona = 0;
            }
        }

    }
}
