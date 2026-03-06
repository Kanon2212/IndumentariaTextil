using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Windows.Forms.DataVisualization.Charting;
using System.Data.SqlClient;


namespace IndumentariaTextil
{
    public partial class LoginSelector : Form
    {
        public Panel panelcontenedor;

        private List<Label> etiquetasOriginales = new List<Label>();
        // 1) Crear un DataTable vacío
        DataTable dt = new DataTable();

        public LoginSelector()
        {
            InitializeComponent();

            // Guardamos las etiquetas originales en la lista al iniciar el formulario
            etiquetasOriginales.Add(lbl_They_Clarity);
            etiquetasOriginales.Add(lbl_HoraActual);
            etiquetasOriginales.Add(lbl_FechaActual);
            etiquetasOriginales.Add(lbl_Derechos_Reservados);

        }

        //////////////////////////////////////////////////////////////////////////////////
        
        private void btn_Cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_Maximizar_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void btn_Minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btn_SalirDelSistewma_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //////////////////////////////////////////////////////////////////////////////////
        
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void BarraTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        //////////////////////////////////////////////////////////////////////////////////
        
        private void Timer1_Tick(object sender, EventArgs e)
        {
            lbl_HoraActual.Font = new Font("Arial", 60, FontStyle.Regular);
            lbl_HoraActual.Text = DateTime.Now.ToString("HH:mm:ss");

            lbl_FechaActual.Font = new Font("Arial", 20);
            lbl_FechaActual.Text = DateTime.Now.ToString("dd MMMM yyyy");
        }

        private void PanelContenedor_Paint(object sender, PaintEventArgs e)
        {
            timer1.Interval = 1000;
            timer1.Tick += Timer1_Tick;
            timer1.Start();
        }

        //////////////////////////////////////////////////////////////////////////////////

        private void btn_Inicio_Click(object sender, EventArgs e)
        { 
            // Limpia el PanelContenedor
            this.PanelContenedor.Controls.Clear();

            // Vuelve a agregar las etiquetas originales al panel
            foreach (var etiqueta in etiquetasOriginales)
            {
                this.PanelContenedor.Controls.Add(etiqueta);
            }

            // Volver a agregar el Chart al PanelContenedor
            this.PanelContenedor.Controls.Add(GraficoEstadistico);

            // Actualizar el gráfico con los datos actuales
            ActualizarGraficoProductosMasVendidos();
        }

        private void btn_Administrador_Click(object sender, EventArgs e)
        {
            // Crear la instancia de LoginEmpleado
            LoginAdministrador loginadministrador = new LoginAdministrador();

            // Establecer LoginSelector como el propietario de LoginEmpleado
            loginadministrador.Owner = this;

            // Cargar el formulario de administrador en el PanelContenedor
            CargarFormularioEnPanel(loginadministrador);
        }

        private void btn_Empleado_Click(object sender, EventArgs e)
        {
            // Crear la instancia de LoginEmpleado
            LoginEmpleado loginempleado = new LoginEmpleado();

            // Establecer LoginSelector como el propietario de LoginEmpleado
            loginempleado.Owner = this;

            // Cargar el formulario de administrador en el PanelContenedor
            CargarFormularioEnPanel(loginempleado);
        }

        //////////////////////////////////////////////////////////////////////////////////

        public void CargarFormularioEnPanel(Form formulario)
        {
            PanelContenedor.Controls.Clear(); // Limpiar el panel antes de cargar un nuevo formulario
            formulario.TopLevel = false; // Configura para que el formulario sea contenido del panel y no de nivel superior
            formulario.Dock = DockStyle.Fill; // Ajusta el formulario al tamaño del panel
            PanelContenedor.Controls.Add(formulario); // Agregar el formulario al panel
            formulario.Show(); // Muestra el formulario
        }

        public void CargarFormularioEnPanelVertical(Form formulario)
        {
            PanelContenedorVertical.Controls.Clear(); // Limpiar el panel antes de cargar un nuevo formulario
            formulario.TopLevel = false; // Configura para que el formulario sea contenido del panel y no de nivel superior
            formulario.Dock = DockStyle.Fill; // Ajusta el formulario al tamaño del panel
            PanelContenedorVertical.Controls.Add(formulario); // Agregar el formulario al panel
            formulario.Show(); // Muestra el formulario
        }

        ///////////////////////////////////////////////////////////////////////////////////

        public void VolverPanelInicial()
        {
            // Limpiar y restaurar el PanelContenedor
            PanelContenedor.Controls.Clear();

            foreach (var etiqueta in etiquetasOriginales)
            {
                PanelContenedor.Controls.Add(etiqueta);
            }

            PanelContenedor.Controls.Add(GraficoEstadistico);

            // Limpiar el PanelContenedorVertical
            PanelContenedorVertical.Controls.Clear();

            // Opcional: Agrega aquí contenido predeterminado al PanelContenedorVertical si es necesario
            PanelContenedorVertical.Controls.Add(Picture_Box_Logo);
            PanelContenedorVertical.Controls.Add(btn_Inicio);
            PanelContenedorVertical.Controls.Add(lbl_IniciarComo);
            PanelContenedorVertical.Controls.Add(btn_Administrador);
            PanelContenedorVertical.Controls.Add(btn_Empleado);
            PanelContenedorVertical.Controls.Add(btn_SalirDelSistema);
        }

        public string NombreUsuarioEmpleado
        {
            get => lbl_Usuario.Text;
            set => lbl_Usuario.Text = $"{value}";
        }

        public string NombreUsuarioAdministrador
        {
            get => lbl_Usuario.Text;
            set => lbl_Usuario.Text = $"{value}";
        }

        public void RestablecerLabelUsuario()
        {
            // Cambiar el texto del Label a su estado inicial
            lbl_Usuario.Text = ""; // Texto predeterminado o estado inicial
        }

        public int Id_LoginEmpleado { get; set; }

        private void LoginSelector_Load(object sender, EventArgs e)
        {
            ActualizarGraficoProductosMasVendidos();
        }

        public void ActualizarGraficoProductosMasVendidos()
        {
            string cadenaConexion = "server=localhost; database=Indumentaria_Textil; integrated security=true";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();
                string query = @"
                SELECT v.Producto, SUM(v.Cantidad) AS TotalVendida
                FROM MenuEmpleadoRegistroDeVenta v
                INNER JOIN Categorias c ON v.Producto = c.Tipo
                GROUP BY v.Producto
                ORDER BY TotalVendida DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                GraficoEstadistico.Series.Clear();
                GraficoEstadistico.ChartAreas.Clear();
                GraficoEstadistico.Legends.Clear();

                ChartArea chartArea = new ChartArea();
                chartArea.BackColor = Color.FromArgb(10, 30, 50);
                chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(50, 50, 50);
                chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(50, 50, 50);
                chartArea.AxisX.LabelStyle.ForeColor = Color.White;
                chartArea.AxisY.LabelStyle.Font = new Font("Montserrat", 16, FontStyle.Bold); // Cambia aquí el tamaño
                chartArea.AxisY.LabelStyle.ForeColor = Color.White;
                chartArea.AxisX.LineColor = Color.White;
                chartArea.AxisY.LineColor = Color.White;
                chartArea.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Solid;
                chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Solid;
                chartArea.AxisX.MajorGrid.LineWidth = 1;
                chartArea.AxisY.MajorGrid.LineWidth = 1;
                chartArea.AxisX.TitleForeColor = Color.White;
                chartArea.AxisY.TitleForeColor = Color.White;
                chartArea.AxisX.MajorTickMark.LineColor = Color.White;
                chartArea.AxisY.MajorTickMark.LineColor = Color.White;

                // Cambiar a gráfico horizontal (Bar)
                chartArea.AxisX.IsReversed = false;
                GraficoEstadistico.ChartAreas.Add(chartArea);

                Legend legend = new Legend();
                legend.Docking = Docking.Top;
                legend.ForeColor = Color.White;
                legend.Font = new Font("Montserrat", 14, FontStyle.Bold);
                legend.BackColor = Color.FromArgb(10, 30, 50);  // Fondo oscuro igual que el gráfico
                legend.BorderColor = Color.FromArgb(10, 30, 50); // Elimina bordes blancos
                GraficoEstadistico.Legends.Add(legend);

                Series series = new Series("Productos");
                series.ChartType = SeriesChartType.Bar;
                series.Color = Color.FromArgb(0, 180, 180);
                series.IsValueShownAsLabel = true;
                series.LabelForeColor = Color.White;
                series.Font = new Font("Montserrat", 14, FontStyle.Bold);
                series["PointWidth"] = "0.6";

                while (reader.Read())
                {
                    string producto = reader["Producto"].ToString();
                    int cantidad = Convert.ToInt32(reader["TotalVendida"]);
                    series.Points.AddXY(producto, cantidad);
                }

                GraficoEstadistico.Series.Add(series);

                GraficoEstadistico.BackColor = Color.FromArgb(10, 30, 50);
                GraficoEstadistico.BorderSkin.SkinStyle = BorderSkinStyle.None;

                reader.Close();
            }
        }
    }
}


