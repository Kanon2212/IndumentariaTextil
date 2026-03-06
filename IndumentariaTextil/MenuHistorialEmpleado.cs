using ClosedXML.Excel;
using DocumentFormat.OpenXml.Vml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // <-- Asegúrate de tener esta línea
using Negocios;
using System.Data.SqlClient;

namespace IndumentariaTextil
{
    public partial class MenuHistorialEmpleado : Form
    {
        ConexionSQLN conexionSQLN = new ConexionSQLN();
        private string nombreUsuario;

        public MenuHistorialEmpleado(string nombreUsuario)
        {
            InitializeComponent();
            this.nombreUsuario = nombreUsuario; // Almacena el nombre del usuario autenticado
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void EstilizarDataGridView()
        {
            // Quitar bordes externos
            dgb_HistorialEmpleado.BorderStyle = BorderStyle.None;

            // Color uniforme para todas las filas
            dgb_HistorialEmpleado.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(001, 74, 112);
            dgb_HistorialEmpleado.DefaultCellStyle.ForeColor = Color.White; // Color del texto

            // Bordes de celdas
            dgb_HistorialEmpleado.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Color de fondo y texto para la selección
            dgb_HistorialEmpleado.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(001, 50, 77);
            dgb_HistorialEmpleado.DefaultCellStyle.SelectionForeColor = Color.White;

            // Color de fondo general
            dgb_HistorialEmpleado.BackgroundColor = Color.White;

            // Deshabilitar estilos visuales predeterminados
            dgb_HistorialEmpleado.EnableHeadersVisualStyles = false;

            // Estilo del encabezado
            dgb_HistorialEmpleado.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgb_HistorialEmpleado.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(20, 25, 72);
            dgb_HistorialEmpleado.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgb_HistorialEmpleado.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Montserrat", 12, FontStyle.Bold);


            // Ajuste de altura de filas y encabezados
            dgb_HistorialEmpleado.RowTemplate.Height = 40;
            dgb_HistorialEmpleado.ColumnHeadersHeight = 50;

            // Ajuste de tamaño de las columnas
            dgb_HistorialEmpleado.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Deshabilitar la posibilidad de agregar nuevas filas desde la interfaz
            dgb_HistorialEmpleado.AllowUserToAddRows = false;

            // Deshabilitar el modo de selección múltiple
            dgb_HistorialEmpleado.MultiSelect = false;

            // Ajustar el modo de selección
            dgb_HistorialEmpleado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////

        private void ConfigurarAnchoColumnas()
        {
            if (dgb_HistorialEmpleado.Columns.Contains("Id"))
            {
                dgb_HistorialEmpleado.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                //dgb_EmpleadoRegistro.Columns["Id"].DisplayIndex = 0;
            }

            if (dgb_HistorialEmpleado.Columns.Contains("Usuario"))
            {
                dgb_HistorialEmpleado.Columns["Usuario"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                //dgb_EmpleadoRegistro.Columns["Usuario"].DisplayIndex = 1;
            }

            if (dgb_HistorialEmpleado.Columns.Contains("Producto"))
            {
                dgb_HistorialEmpleado.Columns["Producto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                //dgb_EmpleadoRegistro.Columns["Producto"].DisplayIndex = 2;
            }

            if (dgb_HistorialEmpleado.Columns.Contains("Tamaño"))
            {
                dgb_HistorialEmpleado.Columns["Tamaño"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                //dgb_EmpleadoRegistro.Columns["Tamaño"].DisplayIndex = 3;
            }

            if (dgb_HistorialEmpleado.Columns.Contains("Estilo"))
            {
                dgb_HistorialEmpleado.Columns["Estilo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                //    dgb_EmpleadoRegistro.Columns["Estilo"].DisplayIndex = 4;
                //}

                if (dgb_HistorialEmpleado.Columns.Contains("Tela"))
                {
                    dgb_HistorialEmpleado.Columns["Tela"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    //dgb_EmpleadoRegistro.Columns["Tela"].DisplayIndex = 5;
                }

                if (dgb_HistorialEmpleado.Columns.Contains("Color"))
                {
                    dgb_HistorialEmpleado.Columns["Color"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    //dgb_EmpleadoRegistro.Columns["Color"].DisplayIndex = 6;
                }

                if (dgb_HistorialEmpleado.Columns.Contains("Cantidad"))
                {
                    dgb_HistorialEmpleado.Columns["Cantidad"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    //dgb_EmpleadoRegistro.Columns["Cantidad"].DisplayIndex = 7;
                }

                if (dgb_HistorialEmpleado.Columns.Contains("Pago"))
                {
                    dgb_HistorialEmpleado.Columns["Pago"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    //dgb_EmpleadoRegistro.Columns["Pago"].DisplayIndex = 8;
                }

                if (dgb_HistorialEmpleado.Columns.Contains("Fecha"))
                {
                    dgb_HistorialEmpleado.Columns["Fecha"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    //dgb_EmpleadoRegistro.Columns["Fecha"].DisplayIndex = 9;
                }

                if (dgb_HistorialEmpleado.Columns.Contains("Total"))
                {
                    dgb_HistorialEmpleado.Columns["Total"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    //dgb_EmpleadoRegistro.Columns["Total"].DisplayIndex = 10;
                }

            }
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_CrearVenta_Click(object sender, EventArgs e)
        {
            // Obtener el LoginSelector como propietario del formulario
            LoginSelector loginselector = (LoginSelector)this.Owner;

            if (loginselector != null)
            {
                string nombreUsuario = loginselector.NombreUsuarioEmpleado;

                // Crear instancia del formulario de registro de venta
                MenuEmpleadoRegistroDeVenta menuempleadoregistrodeventa = new MenuEmpleadoRegistroDeVenta(nombreUsuario);
                menuempleadoregistrodeventa.Owner = loginselector;

                // Mostrarlo en el PanelContenedor
                loginselector.CargarFormularioEnPanel(menuempleadoregistrodeventa);
            }
            else
            {
                MessageBox.Show("No se pudo acceder al panel principal.");
            }
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void MenuHistorialEmpleado_Load(object sender, EventArgs e)
        {
            EstilizarDataGridView();
            ConfigurarAnchoColumnas();
            CargarRegistro();
            CargarTotalVentasDelUsuario();
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void CargarTotalVentasDelUsuario()
        {
            decimal totalVentas = 0;

            // Recorremos las filas del DataGridView (ya filtradas por usuario)
            foreach (DataGridViewRow row in dgb_HistorialEmpleado.Rows)
            {
                if (row.Cells["Total"].Value != null && decimal.TryParse(row.Cells["Total"].Value.ToString(), out decimal valor))
                {
                    totalVentas += valor;
                }
            }

            // Mostrar en el Label
            lbl_TotalVenta.Text = $"Total: {totalVentas:N2}";
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void CargarRegistro()
        {
            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                con.Open();

                // Query para obtener solo las ventas del empleado actual
                string query = "SELECT * FROM MenuEmpleadoRegistroDeVenta WHERE Usuario = @Usuario";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@Usuario", nombreUsuario);  // Filtra por el usuario

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgb_HistorialEmpleado.DataSource = dt;
            }

            if (dgb_HistorialEmpleado.Columns.Contains("Id"))
            {
                dgb_HistorialEmpleado.Columns["Id"].Visible = false;
            }
        }

        //////////////////////////////////////////////////////////////////////////////////////////////
    }
}

