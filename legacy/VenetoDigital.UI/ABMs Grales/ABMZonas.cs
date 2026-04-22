using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using VenetoDigital.EF;
using System.IO;
using System.Linq;
using VenetoDigital.Busines;

namespace VenetoDigital.UI
{
    public partial class ABMZonas : Form
    {
        string Serverpath;
        ZonaBiz zonaBiz;
        ConfiguracionBiz configBiz;

        public ABMZonas()
        {
            InitializeComponent();
            zonaBiz = new ZonaBiz();
            configBiz = new ConfiguracionBiz();
            dtgListado.AutoGenerateColumns = false;
        }

        private void ListarAllZonas()
        {
            var zonas = from l in zonaBiz.GetAll()
                        select new
                        {
                            Id = l.Id,
                            Nombre = l.Nombre,
                            Nota = l.Nota
                        };
            dtgListado.DataSource = zonas.ToList();
        }

        private void Accion_Agregar()
        {
            DetalleZonas detalle = new DetalleZonas();
            detalle.Text = "Nueva Zona";
            detalle.ShowDialog();
            mostrarImagen((Int32)dtgListado.SelectedRows[0].Cells["Id"].Value);
        }

        private void Accion_Editar()
        {
            if (dtgListado.Rows.Count != 0)
            {
                DetalleZonas detalle = new DetalleZonas(Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value), dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString());
                detalle.Text = "Detalle Zona: " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString();
                detalle.ShowDialog();
                mostrarImagen((Int32)dtgListado.SelectedRows[0].Cells["Id"].Value);
            }
            else
                MessageBox.Show("No hay una Zona Seleccionada");
        }

        private void Accion_Eliminar()
        {
            if (MessageBox.Show("Esta seguro que desea eliminar la Zona " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString().Trim() + " ", "Atencion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int ID = Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value);
                zonaBiz.Delete(ID);
            }

            ListarAllZonas();
            txtTextoBusqueda.Focus();
        }

        private void Accion_Buscar()
        {
            string textoBusqueda = txtTextoBusqueda.Text;

            if (textoBusqueda != "")
            {
                var zonas = from l in zonaBiz.GetByNombre(textoBusqueda)
                            select new
                            {
                                Id = l.Id,
                                Nombre = l.Nombre,
                                Nota = l.Nota
                            };

                dtgListado.DataSource = zonas.ToList();
            }
            else
                txtTextoBusqueda.Focus();
        }

        private void ABMZonas_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                    Accion_Agregar();
                    break;
                case Keys.F4:
                    Accion_Editar();
                    break;
                case Keys.F6:
                    Accion_Eliminar();
                    break;
            }
        }

        private void Accion_Imprimir()
        {
            Cursor.Current = Cursors.WaitCursor;
            DataTable tablaImpresion = new DataTable();
            tablaImpresion.Columns.Add(new DataColumn("Id", Type.GetType("System.String")));
            tablaImpresion.Columns.Add(new DataColumn("Nombre", Type.GetType("System.String")));


            foreach (DataGridViewRow rw in dtgListado.Rows)
            {
                DataRow dr = tablaImpresion.NewRow();
                dr["Id"] = 1;
                dr["Nombre"] = rw.Cells["Nombre"].ToString();
                tablaImpresion.Rows.Add(dr);
            }

            //SimpleReportViewer viewer = new SimpleReportViewer();
            //viewer.dataSource = tablaImpresion;
            //VenetoDigital.UI.Reportes.RptZona rpt = new Reportes.RptZona();
            //viewer.ShowReport(rpt);
            Cursor.Current = Cursors.Default;
        }

        private void DetalleZonas_Click()
        {
            if (dtgListado.Rows.Count != 0)
            {
                DetalleZonas detalle = new DetalleZonas(Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value), dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString());
                detalle.Text = "Detalle Zona: " + dtgListado.SelectedRows[0].Cells["Nombre"].Value.ToString();
                detalle.ShowDialog();
                mostrarImagen((Int32)dtgListado.SelectedRows[0].Cells["Id"].Value);

            }
            else
            {
                MessageBox.Show("No hay una Zona Seleccionada");
            }
        }

        public void mostrarImagen(int IdZonaSel)
        {
            ptbImagen.ImageLocation = "";
            ptbImagen.ImageLocation = Path.GetFullPath(Serverpath + "\\Images\\Zonas\\Zona_" + IdZonaSel + ".jpg");
        }


        private void ABMZonas_Load(object sender, EventArgs e)
        {
            ListarAllZonas();
            Serverpath = configBiz.GetByNombre("ServerIp");
            mostrarImagen(Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value));

        }

        private void dtgListado_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            mostrarImagen(Convert.ToInt32(dtgListado.SelectedRows[0].Cells["Id"].Value));
        }

        private void botonBarraAgregar_Click(object sender, EventArgs e)
        {
            Accion_Agregar();
        }

        private void botonBarraEditar_Click(object sender, EventArgs e)
        {
            Accion_Editar();
        }

        private void botonBarraEliminar_Click(object sender, EventArgs e)
        {
            Accion_Eliminar();
        }

        private void botonBarraImprimir_Click(object sender, EventArgs e)
        {
            Accion_Imprimir();
        }

        private void botonBarraBuscar_Click(object sender, EventArgs e)
        {
            Accion_Buscar();
        }

        private void txtTextoBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            Accion_Buscar();
        }
    }
}

