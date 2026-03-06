using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Negocios;

namespace IndumentariaTextil
{
    public partial class LoginAdministrador : Form
    {
        ConexionSQLN cn = new ConexionSQLN();

        public LoginAdministrador()
        {
            InitializeComponent();
        }

        private void btn_Acceder_Click(object sender, EventArgs e)
        {
            // Obtener el formulario principal LoginSelector como propietario
            LoginSelector loginselector = (LoginSelector)this.Owner;

            if (cn.conSQLAdministrador(txt_Usuario_ADMIN.Text, txt_Password_ADMIN.Text) == 1)
            {
                // Obtener el nombre del usuario ingresado
                string nombreUsuario = txt_Usuario_ADMIN.Text;

                // Actualizar el Label en el PanelTop con el nombre del usuario
                loginselector.NombreUsuarioAdministrador = nombreUsuario;

                // Crear una instancia de MenuPrincipalEmpleado y MenuVerticalEmpleado
                MenuAdministradorEmpleado menuprincipaladministrador = new MenuAdministradorEmpleado();
                MenuVerticalAdministrador menuverticaladministrador = new MenuVerticalAdministrador(loginselector.panelcontenedor);  // Pasamos PanelContenedor

                // Establecer LoginSelector como propietario del formulario MenuVerticalEmpleado
                menuverticaladministrador.Owner = loginselector;  // Establecer el propietario correctamente

                // Cargar MenuPrincipalEmpleado en el PanelContenedor de LoginSelector
                loginselector.CargarFormularioEnPanel(menuprincipaladministrador);
                loginselector.CargarFormularioEnPanelVertical(menuverticaladministrador);

                // Ocultar el formulario actual después de cargar el menú
                this.Hide();
            }
            else
            {
                MessageBox.Show("El nombre de usuario o contraseña no son correctos",
                                "Error de Autenticacion",
                                MessageBoxButtons.OK, 
                                MessageBoxIcon.Error);
            }
        }
    }
}
