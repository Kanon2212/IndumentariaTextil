using Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IndumentariaTextil
{
    public partial class LoginEmpleado : Form
    {
        ConexionSQLN cn = new ConexionSQLN();

        public LoginEmpleado()
        {
            InitializeComponent();
        }

        private void btn_Acceder_Click(object sender, EventArgs e)
        { 
            LoginSelector loginselector = (LoginSelector)this.Owner;

            if (cn.conSQLEmpleado(txt_Usuario_EMPLEADO.Text, txt_Password_EMPLEADO.Text) == 1)
            {
                string nombreUsuario = txt_Usuario_EMPLEADO.Text;

                // Establecer el nombre del empleado en el LoginSelector
                loginselector.NombreUsuarioEmpleado = nombreUsuario;

                // Crear el formulario para MenuEmpleadoRegistroDeVenta
                MenuHistorialEmpleado menuempleadoventa = new MenuHistorialEmpleado(nombreUsuario);
                MenuVerticalEmpleado menuverticalempleado = new MenuVerticalEmpleado(loginselector.panelcontenedor);  // Pasamos PanelContenedor

                // Establecer LoginSelector como propietario del formulario MenuVerticalEmpleado
                menuverticalempleado.Owner = loginselector;  // Establecer el propietario correctamente
                menuempleadoventa.Owner = loginselector;

                // Cargar los formularios en los paneles
                loginselector.CargarFormularioEnPanel(menuempleadoventa);
                loginselector.CargarFormularioEnPanelVertical(menuverticalempleado);


                // Ocultar el formulario actual después de cargar el menú
                this.Hide();

            }
            else
            {
                MessageBox.Show("El nombre de usuario o contraseña no son correctos.",
                                 "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}


