using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VenetoDigital.EF;

namespace VenetoDigital.UI.Pedidos
{
    public partial class frmAgregarDomicilioAlternativo : Form
    {
        entidadesVenetoDigital context;
        Cliente cliente;
        bool datosModificados = false;

        public frmAgregarDomicilioAlternativo(entidadesVenetoDigital ctxContext, Cliente clienteSeleccionado)
        {
            InitializeComponent();

            context = ctxContext;
            cliente = clienteSeleccionado;

            CargarComboCalles();            
        }
        
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public DialogResult ShowDialog(out bool result)
        {
            DialogResult dialogResult = base.ShowDialog();
            result = datosModificados;
            return dialogResult;
        }

        private void CargarComboCalles()
        {
            Int32 idLocalidad = context.Persona.OfType<Cliente>().Include("Domicilio.Calle.Localidad").Where(o => o.Id == cliente.Id).FirstOrDefault().Domicilio.Calle.Localidad.Id;
            var calles = context.Calle.Where(l => l.Localidad.Id == idLocalidad && l.FechaBaja == null).ToList();
            cmbCalles.ValueMember = "Id";
            cmbCalles.DisplayMember = "Nombre";
            cmbCalles.DataSource = null;
            cmbCalles.DataSource = calles;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            GuardarDatos();
        }

        private void GuardarDatos()
        {
            if (cmbCalles.SelectedValue == null || txtNumero.Text == "") MessageBox.Show("Debe llenar calle y número como mínimo");
            else
            {
                int idCalle = Convert.ToInt32(cmbCalles.SelectedValue);

                Domicilio newDomicilio = new Domicilio();
                
                Calle calle = context.Calle.Where(c => c.Id == idCalle).FirstOrDefault();
                TipoDomicilio tipoDomicilio = context.TipoDomicilio.Where(t => t.Id == 1).FirstOrDefault();
                Barrio barrio = context.Barrio.Where(b => b.Id == 1).FirstOrDefault();
                SubZonaEntreCalles subZonaEntreCalles = context.SubZonaEntreCalles.Where(s => s.Id == 1).FirstOrDefault();                                                        
                
                newDomicilio.Numero = txtNumero.Text;
                newDomicilio.Piso = txtPiso.Text;
                newDomicilio.Departamento = txtDepto.Text;
                newDomicilio.Torre = txtTorre.Text;
                newDomicilio.Calle = calle;
                newDomicilio.TipoDomicilio = tipoDomicilio;
                newDomicilio.Barrio = barrio;
                newDomicilio.SubZonaEntreCalles = subZonaEntreCalles;    
                          
                cliente.DomicilioAlternativo.Add(newDomicilio);                

                datosModificados = true;
                this.Close();
            }           
        }       

        private void frmAgregarDomicilioAlternativo_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    GuardarDatos();
                    break;

                case Keys.Escape:
                    this.Close();
                    break;
            }
        }
    }
}
