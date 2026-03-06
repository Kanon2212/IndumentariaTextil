using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IndumentariaTextil
{
    public partial class MenuVerticalEmpleado : Form
    {
        public MenuVerticalEmpleado(Panel panelcontenedor)
        {
            InitializeComponent();
        }

        //////////////////////////////////////////////////////////////////////////////

        private void timer2_Tick(object sender, EventArgs e)
        {
            lbl_HoraActual.Font = new Font("Arial", 30, FontStyle.Regular);
            lbl_HoraActual.Text = DateTime.Now.ToString("HH:mm:ss");

            lbl_FechaActual.Font = new Font("Arial", 15);
            lbl_FechaActual.Text = DateTime.Now.ToString("dd MMMM yyyy");
        }

        //////////////////////////////////////////////////////////////////////////////

        private void MenuVerticalEmpleado_Load(object sender, EventArgs e)
        {
            timer2.Interval = 1000;
            timer2.Tick += timer2_Tick;
            timer2.Start();
        }

        //////////////////////////////////////////////////////////////////////////////
        
        private void btn_Stock_Click(object sender, EventArgs e)
        {
            // Obtener el formulario principal LoginSelector como propietario
            LoginSelector loginselector = (LoginSelector)this.Owner;

            if (loginselector != null)
            {
                // Crear una instancia de MenuEmpleadoStock
                MenuEmpleadoStock menuempleadostock = new MenuEmpleadoStock();

                // Cargar MenuEmpleadoStock en el PanelContenedor de LoginSelector
                loginselector.CargarFormularioEnPanel(menuempleadostock);
            }
            else
            {
                MessageBox.Show("No se pudo acceder al formulario de stock.");
            }
        }

        //////////////////////////////////////////////////////////////////////////////

        private void btn_RegistroVentas_Click(object sender, EventArgs e)
        {
            // Obtener el formulario principal LoginSelector como propietario
            LoginSelector loginselector = (LoginSelector)this.Owner;
            if (loginselector != null)
            {
                // Obtener el nombre del usuario desde LoginSelector
                string nombreUsuario = loginselector.NombreUsuarioEmpleado;

                // Crear una instancia de MenuEmpleadoRegistroDeVenta pasando el nombre del usuario
                MenuHistorialEmpleado menuempleadoventa = new MenuHistorialEmpleado(nombreUsuario);

                // Asignar el Owner correctamente (LoginSelector)
                menuempleadoventa.Owner = (loginselector);

                // Cargar MenuEmpleadoRegistroDeVenta en el PanelContenedor de LoginSelector
                loginselector.CargarFormularioEnPanel(menuempleadoventa);
            }
            else
            {
                MessageBox.Show("No se pudo acceder al formulario de stock.");
            }
        }

        //////////////////////////////////////////////////////////////////////////////

        private void btn_VolverAtras_Click(object sender, EventArgs e)
        {
            // Verificar si el propietario es el formulario LoginSelector
            LoginSelector loginselector = this.Owner as LoginSelector;

            if (loginselector != null)
            {
                // Restablecer el texto del Label en el PanelTop
                loginselector.RestablecerLabelUsuario();

                // Restaurar los paneles en el formulario principal
                loginselector.VolverPanelInicial();
            }

            // Cerrar el formulario actual
            this.Close();
        }

        //////////////////////////////////////////////////////////////////////////////
    }
}
