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
    public partial class MenuAdministradorCrearCategoria : Form
    {
        public MenuAdministradorCrearCategoria()
        {
            InitializeComponent();
            dgb_AdministradorNuevaCategoria.CellClick += dgb_AdministradorNuevaCategoria_CellClick;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void MenuAdministradorCrearCategoria_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            EstilizarDataGridView();
            ConfigurarAnchoColumnas();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void CargarCategorias()
        {
            string cadenaConexion = "server=localhost; database=Indumentaria_Textil; integrated security=true";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();
                string query = "SELECT * FROM Categorias";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgb_AdministradorNuevaCategoria.DataSource = dt; // Asegurate que sea el mismo nombre que tu control
            }

            if (dgb_AdministradorNuevaCategoria.Columns.Contains("Id"))
            {
                dgb_AdministradorNuevaCategoria.Columns["Id"].Visible = false;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_AgregarCategoria_Click(object sender, EventArgs e)
        {
            string tipo = txt_Tipo.Text.Trim();
            string estilo = txt_Estilo.Text.Trim();
            string tamaño = txt_Tamaños.Text.Trim();
            string color = txt_Color.Text.Trim();
            string tela = txt_Tela.Text.Trim();

            // Verificar si al menos un campo está completo
            if (string.IsNullOrWhiteSpace(tipo) &&
                string.IsNullOrWhiteSpace(estilo) &&
                string.IsNullOrWhiteSpace(tamaño) &&
                string.IsNullOrWhiteSpace(color) &&
                string.IsNullOrWhiteSpace(tela))
            {
                MessageBox.Show("Debe completar al menos un campo para agregar una categoría.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                try
                {
                    conn.Open();

                    // 1) Insertar la nueva categoría sin verificar duplicados
                    string queryInsert = "INSERT INTO Categorias (Tipo, Estilo, Tamaño, Color, Tela) VALUES (@Tipo, @Estilo, @Tamaño, @Color, @Tela)";
                    SqlCommand cmdInsert = new SqlCommand(queryInsert, conn);
                    cmdInsert.Parameters.AddWithValue("@Tipo", tipo);
                    cmdInsert.Parameters.AddWithValue("@Estilo", estilo);
                    cmdInsert.Parameters.AddWithValue("@Tamaño", tamaño);
                    cmdInsert.Parameters.AddWithValue("@Color", color);
                    cmdInsert.Parameters.AddWithValue("@Tela", tela);

                    cmdInsert.ExecuteNonQuery();

                    MessageBox.Show("Categoría agregada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarCategorias();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al agregar la categoría: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void LimpiarCampos()
        {
            txt_Tipo.Text = "";
            txt_Estilo.Text = "";
            txt_Tamaños.Text = "";
            txt_Color.Text = "";
            txt_Tela.Text = "";
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void EstilizarDataGridView()
        {
            // Quitar bordes externos
            dgb_AdministradorNuevaCategoria.BorderStyle = BorderStyle.None;

            // Color uniforme para todas las filas
            dgb_AdministradorNuevaCategoria.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(001, 74, 112);
            dgb_AdministradorNuevaCategoria.DefaultCellStyle.ForeColor = System.Drawing.Color.White; // Color del texto

            // Bordes de celdas
            dgb_AdministradorNuevaCategoria.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Color de fondo y texto para la selección
            dgb_AdministradorNuevaCategoria.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(001, 50, 77);
            dgb_AdministradorNuevaCategoria.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            // Color de fondo general
            dgb_AdministradorNuevaCategoria.BackgroundColor = System.Drawing.Color.White;

            // Deshabilitar estilos visuales predeterminados
            dgb_AdministradorNuevaCategoria.EnableHeadersVisualStyles = false;

            // Estilo del encabezado
            dgb_AdministradorNuevaCategoria.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgb_AdministradorNuevaCategoria.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(20, 25, 72);
            dgb_AdministradorNuevaCategoria.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgb_AdministradorNuevaCategoria.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Montserrat", 12, FontStyle.Bold);


            // Ajuste de altura de filas y encabezados
            dgb_AdministradorNuevaCategoria.RowTemplate.Height = 40;
            dgb_AdministradorNuevaCategoria.ColumnHeadersHeight = 50;

            // Ajuste de tamaño de las columnas
            dgb_AdministradorNuevaCategoria.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Deshabilitar la posibilidad de agregar nuevas filas desde la interfaz
            dgb_AdministradorNuevaCategoria.AllowUserToAddRows = false;

            // Deshabilitar el modo de selección múltiple
            dgb_AdministradorNuevaCategoria.MultiSelect = false;

            // Ajustar el modo de selección
            dgb_AdministradorNuevaCategoria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_BuscarCategoria_Click(object sender, EventArgs e)
        {
            string tipo = txt_Tipo.Text.Trim();
            string estilo = txt_Estilo.Text.Trim();
            string tamanio = txt_Tamaños.Text.Trim();
            string color = txt_Color.Text.Trim();
            string tela = txt_Tela.Text.Trim();

            StringBuilder queryBuilder = new StringBuilder("SELECT * FROM Categorias WHERE 1=1");
            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(tipo))
            {
                queryBuilder.Append(" AND Tipo = @Tipo");
                parameters.Add(new SqlParameter("@Tipo", tipo));
            }
            if (!string.IsNullOrEmpty(estilo))
            {
                queryBuilder.Append(" AND Estilo = @Estilo");
                parameters.Add(new SqlParameter("@Estilo", estilo));
            }
            if (!string.IsNullOrEmpty(tamanio))
            {
                queryBuilder.Append(" AND Tamanio = @Tamanio");
                parameters.Add(new SqlParameter("@Tamanio", tamanio));
            }
            if (!string.IsNullOrEmpty(color))
            {
                queryBuilder.Append(" AND Color = @Color");
                parameters.Add(new SqlParameter("@Color", color));
            }
            if (!string.IsNullOrEmpty(tela))
            {
                queryBuilder.Append(" AND Tela = @Tela");
                parameters.Add(new SqlParameter("@Tela", tela));
            }

            using (SqlConnection conn = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                using (SqlCommand cmd = new SqlCommand(queryBuilder.ToString(), conn))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgb_AdministradorNuevaCategoria.DataSource = dt;
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void dgb_AdministradorNuevaCategoria_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgb_AdministradorNuevaCategoria.Columns[e.ColumnIndex].Name == "btnEliminar")
            {
                int id = Convert.ToInt32(dgb_AdministradorNuevaCategoria.Rows[e.RowIndex].Cells["Id"].Value);

                DialogResult confirm = MessageBox.Show("¿Estás seguro de eliminar esta categoría?",
                                                       "Confirmar eliminación",
                                                       MessageBoxButtons.YesNo,
                                                       MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Categorias WHERE Id = @Id", conn);
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Categoría eliminada correctamente.","Exito", MessageBoxButtons.OK,MessageBoxIcon.Information);
                    CargarCategorias(); // Refrescar el DataGridView
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ConfigurarAnchoColumnas()
        {
            if (!dgb_AdministradorNuevaCategoria.Columns.Contains("btnEliminar"))
            {
                DataGridViewImageColumn colEliminar = new DataGridViewImageColumn
                {
                    Name = "btnEliminar",
                    HeaderText = "Eliminar",
                    Image = Image.FromFile("C:\\TheyClarity\\Proyecto Indumentaria Textil\\IndumentariaTextil\\archivos\\Iconos para el Proyecto\\icono-eliminar.png"), // Ruta al ícono
                };

                colEliminar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colEliminar.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgb_AdministradorNuevaCategoria.Columns.Add(colEliminar);
            }

            // Acomodar la columna al final sin romper
            dgb_AdministradorNuevaCategoria.Columns["btnEliminar"].DisplayIndex = dgb_AdministradorNuevaCategoria.Columns.Count - 1;

            // AutoSize opcional
            dgb_AdministradorNuevaCategoria.Columns["btnEliminar"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    }
}
      


