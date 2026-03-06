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
    public partial class MenuVerticalAdministrador : Form
    {
        public MenuVerticalAdministrador(Panel panelcontenedor)
        {
            InitializeComponent();
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            lbl_HoraActual.Font = new Font("Arial", 30, FontStyle.Regular);
            lbl_HoraActual.Text = DateTime.Now.ToString("HH:mm:ss");

            lbl_FechaActual.Font = new Font("Arial", 15);
            lbl_FechaActual.Text = DateTime.Now.ToString("dd MMMM yyyy");
        }

        private void MenuVerticalAdministrador_Load(object sender, EventArgs e)
        {
            timer3.Interval = 1000;
            timer3.Tick += timer3_Tick;
            timer3.Start();
        }

        private void btn_Empleado_Click(object sender, EventArgs e)
        {
            // Obtener el formulario principal LoginSelector como propietario
            LoginSelector loginselector = (LoginSelector)this.Owner;

            if (loginselector != null)
            {
                // Crear una instancia de MenuEmpleadoStock
                MenuAdministradorEmpleado menuadministradorempleado = new MenuAdministradorEmpleado();

                // Cargar MenuEmpleadoStock en el PanelContenedor de LoginSelector
                loginselector.CargarFormularioEnPanel(menuadministradorempleado);
            }
            else
            {
                MessageBox.Show("No se pudo acceder al formulario de Empleado.");
            }
        }

        private void btn_Proveedores_Click(object sender, EventArgs e)
        {
            // Obtener el formulario principal LoginSelector como propietario
            LoginSelector loginselector = (LoginSelector)this.Owner;

            if (loginselector != null)
            {
                // Crear una instancia de MenuEmpleadoStock
                MenuAdministradorProveedores menuadministradorproveedores = new MenuAdministradorProveedores();

                // Cargar MenuEmpleadoStock en el PanelContenedor de LoginSelector
                loginselector.CargarFormularioEnPanel(menuadministradorproveedores);
            }
            else
            {
                MessageBox.Show("No se pudo acceder al formulario de Proveedores.");
            }
        }

        private void btn_Stock_Click(object sender, EventArgs e)
        {
            // Obtener el formulario principal LoginSelector como propietario
            LoginSelector loginselector = (LoginSelector)this.Owner;

            if (loginselector != null)
            {
                // Crear una instancia de MenuEmpleadoStock
                MenuAdministradorStock menuadministradorstock = new MenuAdministradorStock();

                // Cargar MenuEmpleadoStock en el PanelContenedor de LoginSelector
                loginselector.CargarFormularioEnPanel(menuadministradorstock);
            }
            else
            {
                MessageBox.Show("No se pudo acceder al formulario de Stock.");
            }
        }

        private void btn_CierreCaja_Click(object sender, EventArgs e)
        {
            LoginSelector loginselector = (LoginSelector)this.Owner;

            if (loginselector != null)
            {
                // Obtener el nombre del usuario desde LoginSelector (si está disponible)
                string usuarioActual = loginselector.NombreUsuarioEmpleado;

                // Crear una instancia de MenuEmpleadoReportes pasando el nombre del usuario
                MenuAdministradorReportes menuempleadoreportes = new MenuAdministradorReportes(usuarioActual);

                // Cargar MenuEmpleadoReportes en el PanelContenedor de LoginSelector
                loginselector.CargarFormularioEnPanel(menuempleadoreportes);
            }
            else
            {
                MessageBox.Show("No se pudo acceder al formulario de Reportes.");
            }
        }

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

                // Vuelve a cargar el gráfico
                loginselector.ActualizarGraficoProductosMasVendidos();
            }

            // Cerrar el formulario actual
            this.Close();
        }

        private void btn_GestionCategorias_Click(object sender, EventArgs e)
        {
            // Obtener el formulario principal LoginSelector como propietario
            LoginSelector loginselector = (LoginSelector)this.Owner;

            if (loginselector != null)
            {
                // Crear una instancia de MenuEmpleadoStock
                MenuAdministradorCrearCategoria menuadministradorcrearcategoria = new MenuAdministradorCrearCategoria();

                // Cargar MenuEmpleadoStock en el PanelContenedor de LoginSelector
                loginselector.CargarFormularioEnPanel(menuadministradorcrearcategoria);
            }
            else
            {
                MessageBox.Show("No se pudo acceder al formulario de Categoria.");
            }
        }
    }
}
