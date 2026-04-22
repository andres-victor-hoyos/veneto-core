using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VenetoDigital.EF;
using System.Windows.Forms;

namespace VenetoDigital.UI
{
    static class Global
    {
        private static Int32 _usuario;

        public static Int32 Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
        }

        private static int _perfil;

        public static int Perfil
        {
            get { return _perfil; }
            set { _perfil = value; }
        }

        private static Int32 _planilla;

        public static Int32 Planilla
        {
            get { return _planilla; }
            set { _planilla = value; }
        }

        private static bool _VentaGranelHabilitada;
        public static bool VentaGranelHabilitada
        {
            get { return _VentaGranelHabilitada; }
            set { _VentaGranelHabilitada = value; }
        }

        public static bool UsuarioConPermisosTarjeta
        {
            get
            {
                return Perfil == VenetoDigital.EF.Perfil.Administrador || Perfil == VenetoDigital.EF.Perfil.Auditor;
            }

        }

        public static void CambiarTextoCantidadClientesBarraMain(int? cantidadClientes, Form frm, bool visible)
        {
            ToolStripLabel label = (ToolStripLabel)((StatusStrip)frm.MdiParent.Controls.Find("estado", false)[0]).Items.Find("tsInformativo", false)[0]; ;

            if (visible)
            {
                label.Visible = true;
                label.Text = "Cantidad de Clientes: " + cantidadClientes.ToString();
            }
            else
            {
                label.Visible = false;

            }
        }

        public static decimal PromedioBalde { get; set; }       
        public static string UsuarioNombre { get; internal set; }
    }
}
