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
using Guna.UI2.WinForms.Suite;
using Negocios;


namespace IndumentariaTextil
{
    public partial class MenuEmpleadoStock : Form
    {
        public MenuEmpleadoStock()
        {
            InitializeComponent();
            this.Load += MenuEmpleadoStock_Load;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void MenuEmpleadoStock_Load(object sender, EventArgs e)
        {
            CargarRegistro();
            EstilizarDataGridView();
            ConfigurarAnchoColumnas();
            CargarDatosDesdeStock();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void CargarDatosDesdeStock()
        {
            string cadenaConexion = "server=localhost; database=Indumentaria_Textil; integrated security=true";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT DISTINCT Tipo, Estilo, Tamaño, Color, Tela FROM Categorias", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                HashSet<string> productos = new HashSet<string>();
                HashSet<string> estilos = new HashSet<string>();
                HashSet<string> tamaños = new HashSet<string>();
                HashSet<string> colores = new HashSet<string>();
                HashSet<string> telas = new HashSet<string>();

                while (reader.Read())
                {
                    string producto = reader.IsDBNull(0) ? null : reader.GetString(0);
                    string estilo = reader.IsDBNull(1) ? null : reader.GetString(1);
                    string tamaño = reader.IsDBNull(2) ? null : reader.GetString(2);
                    string color = reader.IsDBNull(3) ? null : reader.GetString(3);
                    string tela = reader.IsDBNull(4) ? null : reader.GetString(4);

                    if (!string.IsNullOrWhiteSpace(producto)) productos.Add(producto);
                    if (!string.IsNullOrWhiteSpace(estilo)) estilos.Add(estilo);
                    if (!string.IsNullOrWhiteSpace(tamaño)) tamaños.Add(tamaño);
                    if (!string.IsNullOrWhiteSpace(color)) colores.Add(color);
                    if (!string.IsNullOrWhiteSpace(tela)) telas.Add(tela);
                }

                reader.Close();

                cbo_TipoStock.Items.Clear();
                cbo_TamañoStock.Items.Clear();
                cbo_EstiloStock.Items.Clear();
                cbo_TelaStock.Items.Clear();
                cbo_CantidadStock.Items.Clear();

                cbo_TipoStock.Items.AddRange(productos.ToArray());
                cbo_TamañoStock.Items.AddRange(estilos.ToArray());
                cbo_EstiloStock.Items.AddRange(tamaños.ToArray());
                cbo_TelaStock.Items.AddRange(colores.ToArray());
                cbo_CantidadStock.Items.AddRange(telas.ToArray());
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_BuscarStock_Click(object sender, EventArgs e)
        {

            // Construir la consulta SQL dinámica según los valores seleccionados
            StringBuilder queryBuilder = new StringBuilder("SELECT Producto, Estilo, Tela, Tamaño, Cantidad FROM MenuAdministradorStock WHERE 1=1");

            if (!string.IsNullOrWhiteSpace(cbo_TipoStock.Text))
            {
                queryBuilder.Append(" AND Producto = @Producto");
            }
            if (!string.IsNullOrWhiteSpace(cbo_EstiloStock.Text))
            {
                queryBuilder.Append(" AND Estilo = @Estilo");
            }
            if (!string.IsNullOrWhiteSpace(cbo_TelaStock.Text))
            {
                queryBuilder.Append(" AND Tela = @Tela");
            }
            if (!string.IsNullOrWhiteSpace(cbo_TamañoStock.Text))
            {
                queryBuilder.Append(" AND Tamaño = @Tamaño");
            }
            if (int.TryParse(cbo_CantidadStock.Text, out int cantidad))
            {
                queryBuilder.Append(" AND Cantidad >= @Cantidad");
            }

            string query = queryBuilder.ToString();

            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Agregar los parámetros sólo si están presentes
                    if (!string.IsNullOrWhiteSpace(cbo_TipoStock.Text))
                    {
                        cmd.Parameters.AddWithValue("@Producto", cbo_TipoStock.Text);
                    }
                    if (!string.IsNullOrWhiteSpace(cbo_EstiloStock.Text))
                    {
                        cmd.Parameters.AddWithValue("@Estilo", cbo_EstiloStock.Text);
                    }
                    if (!string.IsNullOrWhiteSpace(cbo_TelaStock.Text))
                    {
                        cmd.Parameters.AddWithValue("@Tela", cbo_TelaStock.Text);
                    }
                    if (!string.IsNullOrWhiteSpace(cbo_TamañoStock.Text))
                    {
                        cmd.Parameters.AddWithValue("@Tamaño", cbo_TamañoStock.Text);
                    }
                    if (cantidad > 0)
                    {
                        cmd.Parameters.AddWithValue("@Cantidad", cantidad);
                    }

                    // Ejecutar la consulta
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Verificar si hay resultados antes de asignar los datos
                    if (dt.Rows.Count > 0)
                    {
                        dgb_EmpleadoStock.DataSource = dt;
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron productos con los criterios especificados.",
                                        "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }

            // Limpiar los campos después de la búsqueda
            LimpiarCampos();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void LimpiarCampos()
        {
            cbo_TipoStock.SelectedIndex = -1;
            cbo_EstiloStock.SelectedIndex = -1;
            cbo_TelaStock.SelectedIndex = -1;
            cbo_TamañoStock.SelectedIndex = -1;
            cbo_CantidadStock.SelectedIndex = -1;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void CargarRegistro()
        {
            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                con.Open();
                string query = "SELECT Id, Producto, Estilo, Tamaño, Color, Tela, Cantidad FROM MenuAdministradorStock";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgb_EmpleadoStock.DataSource = dt;
            }

            if (dgb_EmpleadoStock.Columns.Contains("Id"))
            {
                dgb_EmpleadoStock.Columns["Id"].Visible = false;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void EstilizarDataGridView()
        {
            // Quitar bordes externos
            dgb_EmpleadoStock.BorderStyle = BorderStyle.None;

            // Color uniforme para todas las filas
            dgb_EmpleadoStock.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(001, 74, 112);
            dgb_EmpleadoStock.DefaultCellStyle.ForeColor = Color.White; // Color del texto

            // Bordes de celdas
            dgb_EmpleadoStock.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Color de fondo y texto para la selección
            dgb_EmpleadoStock.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(001, 50, 77);
            dgb_EmpleadoStock.DefaultCellStyle.SelectionForeColor = Color.White;

            // Color de fondo general
            dgb_EmpleadoStock.BackgroundColor = Color.White;

            // Deshabilitar estilos visuales predeterminados
            dgb_EmpleadoStock.EnableHeadersVisualStyles = false;

            // Estilo del encabezado
            dgb_EmpleadoStock.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgb_EmpleadoStock.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(20, 25, 72);
            dgb_EmpleadoStock.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgb_EmpleadoStock.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Montserrat", 12, FontStyle.Bold);


            // Ajuste de altura de filas y encabezados
            dgb_EmpleadoStock.RowTemplate.Height = 40;
            dgb_EmpleadoStock.ColumnHeadersHeight = 50;

            // Ajuste de tamaño de las columnas
            dgb_EmpleadoStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Deshabilitar la posibilidad de agregar nuevas filas desde la interfaz
            dgb_EmpleadoStock.AllowUserToAddRows = false;

            // Deshabilitar el modo de selección múltiple
            dgb_EmpleadoStock.MultiSelect = false;

            // Ajustar el modo de selección
            dgb_EmpleadoStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ConfigurarAnchoColumnas()
        {
            // Configurar las columnas que no tienen imágenes o botones con tamaños proporcionales
            dgb_EmpleadoStock.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_EmpleadoStock.Columns["Producto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_EmpleadoStock.Columns["Estilo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_EmpleadoStock.Columns["Tamaño"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_EmpleadoStock.Columns["Color"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_EmpleadoStock.Columns["Tela"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_EmpleadoStock.Columns["Cantidad"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgb_EmpleadoStock.Columns["Id"].DisplayIndex = 0;
            dgb_EmpleadoStock.Columns["Producto"].DisplayIndex = 1;
            dgb_EmpleadoStock.Columns["Estilo"].DisplayIndex = 2;
            dgb_EmpleadoStock.Columns["Tamaño"].DisplayIndex = 3;
            dgb_EmpleadoStock.Columns["Color"].DisplayIndex = 4;
            dgb_EmpleadoStock.Columns["Tela"].DisplayIndex = 5;
            dgb_EmpleadoStock.Columns["Cantidad"].DisplayIndex = 6;
        }

       

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    }
}
