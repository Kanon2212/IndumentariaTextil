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
using DocumentFormat.OpenXml.Spreadsheet;
using Negocios;

namespace IndumentariaTextil
{
    public partial class MenuAdministradorStock : Form
    {
        ConexionSQLN conexionSQLN = new ConexionSQLN();
        private int productoIdSeleccionado = 0; // Variable para almacenar el ID del producto seleccionado

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public MenuAdministradorStock()
        {
            InitializeComponent();
            this.Load += MenuAdministradorStock_Load;
            dgb_AdministradorStock.RowHeaderMouseClick += dgb_AdministradorStock_RowHeaderMouseClick;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void MenuAdministradorStock_Load(object sender, EventArgs e)
        {
            CargarProductos();
            CargarItemsComboBox();
            EstilizarDataGridView();
            ConfigurarAnchoColumnas();
            AgregarPunto();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void CargarItemsComboBox()
        {
            string cadenaConexion = "server=localhost; database=Indumentaria_Textil; integrated security=true";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                // Limpiar ComboBox
                cbo_ProductoStock.Items.Clear();
                cbo_EstiloStock.Items.Clear();
                cbo_TamañoStock.Items.Clear();
                cbo_ColorStock.Items.Clear();
                cbo_TelaStock.Items.Clear();

                // Consulta
                SqlCommand cmd = new SqlCommand("SELECT DISTINCT Tipo, Estilo, Tamaño, Color, Tela FROM Categorias", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                HashSet<string> tipos = new HashSet<string>();
                HashSet<string> estilos = new HashSet<string>();
                HashSet<string> tamaños = new HashSet<string>();
                HashSet<string> colores = new HashSet<string>();
                HashSet<string> telas = new HashSet<string>();

                while (reader.Read())
                {
                    string tipo = reader.IsDBNull(0) ? null : reader.GetString(0);
                    string estilo = reader.IsDBNull(1) ? null : reader.GetString(1);
                    string tamaño = reader.IsDBNull(2) ? null : reader.GetString(2);
                    string color = reader.IsDBNull(3) ? null : reader.GetString(3);
                    string tela = reader.IsDBNull(4) ? null : reader.GetString(4);

                    if (!string.IsNullOrWhiteSpace(tipo)) tipos.Add(tipo);
                    if (!string.IsNullOrWhiteSpace(estilo)) estilos.Add(estilo);
                    if (!string.IsNullOrWhiteSpace(tamaño)) tamaños.Add(tamaño);
                    if (!string.IsNullOrWhiteSpace(color)) colores.Add(color);
                    if (!string.IsNullOrWhiteSpace(tela)) telas.Add(tela);
                }

                reader.Close(); // cerrar reader antes de usar conexión otra vez

                // Agregar a los ComboBox
                cbo_ProductoStock.Items.AddRange(tipos.ToArray());
                cbo_EstiloStock.Items.AddRange(estilos.ToArray());
                cbo_TamañoStock.Items.AddRange(tamaños.ToArray());
                cbo_ColorStock.Items.AddRange(colores.ToArray());
                cbo_TelaStock.Items.AddRange(telas.ToArray());
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_AgregarProducto_Click(object sender, EventArgs e)
        {
            // Obtener los valores de los campos
            string color = cbo_ColorStock.Text.Trim();
            string tipo = cbo_ProductoStock.Text.Trim();
            string estilo = cbo_EstiloStock.Text.Trim();
            string tela = cbo_TelaStock.Text.Trim();
            string tamaño = cbo_TamañoStock.Text.Trim();

            // Validar que todos los campos estén llenos
            if (string.IsNullOrEmpty(color) ||
                string.IsNullOrEmpty(tipo) ||
                string.IsNullOrEmpty(estilo) ||
                string.IsNullOrEmpty(tela) ||
                string.IsNullOrEmpty(tamaño))
            {
                MessageBox.Show("Por favor, completa todos los campos antes de Agregar un Producto.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Validar valores numéricos
            if (!int.TryParse(txt_CantidadStock.Text, out int cantidad))
            {
                MessageBox.Show("Por favor, ingresa un valor numérico válido para la casilla Cantidad.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txt_PrecioXUnidad.Text, out decimal precio))
            {
                MessageBox.Show("Por favor, ingresa un valor numérico válido para la casilla Precio.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                con.Open();

                // Verificar si el producto ya existe
                string query = "SELECT COUNT(*) FROM MenuAdministradorStock WHERE Color = @Color AND Producto = @Producto AND Estilo = @Estilo AND Tela = @Tela AND Tamaño = @Tamaño";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Color", color);
                    cmd.Parameters.AddWithValue("@Producto", tipo);
                    cmd.Parameters.AddWithValue("@Estilo", estilo);
                    cmd.Parameters.AddWithValue("@Tela", tela);
                    cmd.Parameters.AddWithValue("@Tamaño", tamaño);

                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Este producto ya existe en el stock. Modifica alguno de los valores o actualiza el existente.",
                                        "Advertencia",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Insertar el nuevo producto
                string insertQuery = "INSERT INTO MenuAdministradorStock (Producto, Estilo, Tamaño, Color, Tela, Cantidad, Precio) " +
                                     "VALUES (@Producto, @Estilo, @Tamaño, @Color, @Tela, @Cantidad, @Precio)";

                using (SqlCommand insertCmd = new SqlCommand(insertQuery, con))
                {
                    insertCmd.Parameters.AddWithValue("@Producto", tipo);
                    insertCmd.Parameters.AddWithValue("@Estilo", estilo);
                    insertCmd.Parameters.AddWithValue("@Tamaño", tamaño);
                    insertCmd.Parameters.AddWithValue("@Color", color);
                    insertCmd.Parameters.AddWithValue("@Tela", tela);
                    insertCmd.Parameters.AddWithValue("@Cantidad", cantidad);
                    insertCmd.Parameters.AddWithValue("@Precio", precio);

                    insertCmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Producto agregado correctamente.");
            CargarProductos(); // Recargar el DataGridView
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void CargarProductos()
        {
            using (SqlConnection con = new SqlConnection("server= localhost; database= Indumentaria_Textil; integrated security= true"))
            {
                con.Open();
                string query = "SELECT * FROM MenuAdministradorStock";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgb_AdministradorStock.DataSource = dt;
            }

            if (dgb_AdministradorStock.Columns.Contains("Id"))
            {
                dgb_AdministradorStock.Columns["Id"].Visible = false;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void dgb_AdministradorStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Asegurarte de que el clic fue en una fila válida
            if (e.RowIndex >= 0)
            {
                // Obtener la fila actual
                DataGridViewRow filaActual = dgb_AdministradorStock.Rows[e.RowIndex];

                // ================================================
                // COLUMNA "SELECCIONAR" (CheckBox)
                // ================================================
                if (dgb_AdministradorStock.Columns[e.ColumnIndex].Name == "btnSeleccionar")
                {
                    // 1) Desmarcar todos los demás CheckBoxes
                    foreach (DataGridViewRow row in dgb_AdministradorStock.Rows)
                    {
                        if (row.Index != e.RowIndex)
                        {
                            row.Cells["btnSeleccionar"].Value = false;
                        }
                    }

                    // 2) Marcar/desmarcar la fila actual
                    bool valorActual = Convert.ToBoolean(filaActual.Cells["btnSeleccionar"].Value ?? false);
                    filaActual.Cells["btnSeleccionar"].Value = !valorActual;  // toggle

                    // 3) Si quedó marcado en 'true', llenamos los TextBox
                    if (!valorActual)
                    {
                        productoIdSeleccionado = Convert.ToInt32(filaActual.Cells["Id"].Value);

                        cbo_ProductoStock.Text = filaActual.Cells["Producto"].Value.ToString();
                        cbo_EstiloStock.Text = filaActual.Cells["Estilo"].Value.ToString();
                        cbo_TamañoStock.Text = filaActual.Cells["Tamaño"].Value.ToString();
                        cbo_ColorStock.Text = filaActual.Cells["Color"].Value.ToString();
                        cbo_TelaStock.Text = filaActual.Cells["Tela"].Value.ToString();
                        txt_CantidadStock.Text = filaActual.Cells["Cantidad"].Value.ToString();
                        txt_PrecioXUnidad.Text = filaActual.Cells["Precio"].Value.ToString();
                    }
                    else
                    {
                        // Si el usuario lo desmarcó, podrías limpiar los TextBox
                        productoIdSeleccionado = 0;
                        cbo_ProductoStock.Text = "";
                        cbo_EstiloStock.Text = "";
                        cbo_TamañoStock.Text = "";
                        cbo_ColorStock.Text = "";
                        cbo_TelaStock.Text = "";
                        txt_CantidadStock.Clear();
                        txt_PrecioXUnidad.Clear();
                    }
                }
                // ================================================
                // COLUMNA "EDITAR"
                // ================================================
                else if (dgb_AdministradorStock.Columns[e.ColumnIndex].Name == "btnActualizar")
                {
                    // Necesitamos el ID para actualizar
                    productoIdSeleccionado = Convert.ToInt32(filaActual.Cells["Id"].Value);

                    if (productoIdSeleccionado > 0)
                    {
                        ActualizarProducto();
                    }
                    else
                    {
                        MessageBox.Show("Por favor, seleccione un producto primero antes de actualizarlo.");
                    }
                }
                // ================================================
                // COLUMNA "ELIMINAR"
                // ================================================
                else if (dgb_AdministradorStock.Columns[e.ColumnIndex].Name == "btnEliminar")
                {
                    // Necesitamos el ID para eliminar
                    productoIdSeleccionado = Convert.ToInt32(filaActual.Cells["Id"].Value);

                    if (productoIdSeleccionado > 0)
                    {
                        EliminarProducto();
                    }
                    else
                    {
                        MessageBox.Show("Por favor, seleccione un empleado primero antes de eliminarlo.");
                    }
                }
                // ================================================
                // CLIC EN OTRAS COLUMNAS: (SIN RELLENAR TEXTBOX)
                // ================================================
                // Si NO quieres que al hacer clic en cualquier otra columna se carguen los TextBox,
                // simplemente NO pongas nada aquí.
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_BuscarStock_Click(object sender, EventArgs e)
        {
            StringBuilder queryBuilder = new StringBuilder("SELECT Id, Producto, Estilo, Tela, Tamaño, Cantidad, Color, Precio FROM MenuAdministradorStock WHERE 1=1");

            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(cbo_ProductoStock.Text))
            {
                queryBuilder.Append(" AND Producto = @Producto");
                parameters.Add(new SqlParameter("@Producto", cbo_ProductoStock.Text));
            }
            if (!string.IsNullOrWhiteSpace(cbo_EstiloStock.Text))
            {
                queryBuilder.Append(" AND Estilo = @Estilo");
                parameters.Add(new SqlParameter("@Estilo", cbo_EstiloStock.Text));
            }
            if (!string.IsNullOrWhiteSpace(cbo_TelaStock.Text))
            {
                queryBuilder.Append(" AND Tela = @Tela");
                parameters.Add(new SqlParameter("@Tela", cbo_TelaStock.Text));
            }
            if (!string.IsNullOrWhiteSpace(cbo_TamañoStock.Text))
            {
                queryBuilder.Append(" AND Tamaño = @Tamaño");
                parameters.Add(new SqlParameter("@Tamaño", cbo_TamañoStock.Text));
            }
            if (!string.IsNullOrWhiteSpace(cbo_ColorStock.Text))
            {
                queryBuilder.Append(" AND Color = @Color");
                parameters.Add(new SqlParameter("@Color", cbo_ColorStock.Text));
            }

            if (int.TryParse(txt_CantidadStock.Text, out int cantidad))
            {
                queryBuilder.Append(" AND Cantidad >= @Cantidad");
                parameters.Add(new SqlParameter("@Cantidad", cantidad));
            }

            if (decimal.TryParse(txt_PrecioXUnidad.Text, out decimal precio))
            {
                queryBuilder.Append(" AND Precio >= @Precio");
                parameters.Add(new SqlParameter("@Precio", precio));
            }

            string query = queryBuilder.ToString();

            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        dgb_AdministradorStock.DataSource = dt;
                        ConfigurarAnchoColumnas();
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron productos con los criterios especificados.",
                                        "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }

            LimpiarCampos();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        
        private void LimpiarCampos()
        {
            productoIdSeleccionado = 0;
            txt_CantidadStock.Clear();
            txt_PrecioXUnidad.Clear();

            // Restablecer los valores de los ComboBox
            cbo_ColorStock.SelectedIndex = -1;
            cbo_ProductoStock.SelectedIndex = -1;
            cbo_EstiloStock.SelectedIndex = -1;
            cbo_TelaStock.SelectedIndex = -1;
            cbo_TamañoStock.SelectedIndex = -1;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void EstilizarDataGridView()
        {
            // Quitar bordes externos
            dgb_AdministradorStock.BorderStyle = BorderStyle.None;

            // Color uniforme para todas las filas
            dgb_AdministradorStock.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(001, 74, 112);
            dgb_AdministradorStock.DefaultCellStyle.ForeColor = System.Drawing.Color.White; // Color del texto

            // Bordes de celdas
            dgb_AdministradorStock.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Color de fondo y texto para la selección
            dgb_AdministradorStock.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(001, 50, 77);
            dgb_AdministradorStock.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            // Color de fondo general
            dgb_AdministradorStock.BackgroundColor = System.Drawing.Color.White;

            // Deshabilitar estilos visuales predeterminados
            dgb_AdministradorStock.EnableHeadersVisualStyles = false;

            // Estilo del encabezado
            dgb_AdministradorStock.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgb_AdministradorStock.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(20, 25, 72);
            dgb_AdministradorStock.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgb_AdministradorStock.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Montserrat", 12, FontStyle.Bold);


            // Ajuste de altura de filas y encabezados
            dgb_AdministradorStock.RowTemplate.Height = 40;
            dgb_AdministradorStock.ColumnHeadersHeight = 50;

            // Ajuste de tamaño de las columnas
            dgb_AdministradorStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Deshabilitar la posibilidad de agregar nuevas filas desde la interfaz
            dgb_AdministradorStock.AllowUserToAddRows = false;

            // Deshabilitar el modo de selección múltiple
            dgb_AdministradorStock.MultiSelect = false;

            // Ajustar el modo de selección
            dgb_AdministradorStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ConfigurarAnchoColumnas()
        {
            //// Establecer el modo de ajuste automático a 'Fill' para que todas las columnas se adapten proporcionalmente
            //dgb_AdministradorStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar las columnas que no tienen imágenes o botones con tamaños proporcionales
            dgb_AdministradorStock.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorStock.Columns["Producto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorStock.Columns["Estilo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorStock.Columns["Tamaño"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorStock.Columns["Color"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorStock.Columns["Tela"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorStock.Columns["Cantidad"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorStock.Columns["Precio"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Configurar las columnas en el orden deseado
            dgb_AdministradorStock.Columns["Id"].DisplayIndex = 0;
            dgb_AdministradorStock.Columns["Producto"].DisplayIndex = 1;
            dgb_AdministradorStock.Columns["Estilo"].DisplayIndex = 2;
            dgb_AdministradorStock.Columns["Tamaño"].DisplayIndex = 3;
            dgb_AdministradorStock.Columns["Color"].DisplayIndex = 4;
            dgb_AdministradorStock.Columns["Tela"].DisplayIndex = 5;
            dgb_AdministradorStock.Columns["Cantidad"].DisplayIndex = 6;
            dgb_AdministradorStock.Columns["Precio"].DisplayIndex = 7;

            if (!dgb_AdministradorStock.Columns.Contains("btnSeleccionar"))
            {
                DataGridViewCheckBoxColumn colSeleccionar = new DataGridViewCheckBoxColumn();
                colSeleccionar.Name = "btnSeleccionar";
                colSeleccionar.HeaderText = "Seleccionar";

                // Centrar el contenido de la celda (el check) y el encabezado
                colSeleccionar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colSeleccionar.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgb_AdministradorStock.Columns.Add(colSeleccionar);
            }

            if (!dgb_AdministradorStock.Columns.Contains("btnActualizar"))
            {
                DataGridViewImageColumn colActualizar = new DataGridViewImageColumn
                {
                    Name = "btnActualizar",
                    HeaderText = "Editar",
                    Image = Image.FromFile("C:\\TheyClarity\\Proyecto Indumentaria Textil\\IndumentariaTextil\\archivos\\Iconos para el Proyecto\\icono-editar.png"), // Ruta al ícono

                };

                // Centrar la imagen y el encabezado
                colActualizar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colActualizar.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgb_AdministradorStock.Columns.Add(colActualizar);
            }

            if (!dgb_AdministradorStock.Columns.Contains("btnEliminar"))
            {
                DataGridViewImageColumn colEliminar = new DataGridViewImageColumn
                {
                    Name = "btnEliminar",
                    HeaderText = "Eliminar",
                    Image = Image.FromFile("C:\\TheyClarity\\Proyecto Indumentaria Textil\\IndumentariaTextil\\archivos\\Iconos para el Proyecto\\icono-eliminar.png"), // Ruta al ícono
                };

                colEliminar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colEliminar.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgb_AdministradorStock.Columns.Add(colEliminar);
            }
            // Hacer que las columnas de los botones también se adapten proporcionalmente
            dgb_AdministradorStock.Columns["btnActualizar"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorStock.Columns["btnEliminar"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Configurar las columnas en el orden deseado
            dgb_AdministradorStock.Columns["btnActualizar"].DisplayIndex = 8;
            dgb_AdministradorStock.Columns["btnEliminar"].DisplayIndex = 9;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ActualizarProducto()
        {
            if (productoIdSeleccionado > 0)
            {
                // Convertir el texto de txt_Cantidad_Stock a entero
                if (int.TryParse(txt_CantidadStock.Text, out int cantidad))
                {
                    // Convertir el texto de txt_Precio_Stock a decimal
                    if (decimal.TryParse(txt_PrecioXUnidad.Text, out decimal precio))
                    {
                        string color = cbo_ColorStock.Text;
                        string tipo = cbo_ProductoStock.Text;
                        string estilo = cbo_EstiloStock.Text;
                        string tela = cbo_TelaStock.Text;
                        string tamaño = cbo_TamañoStock.Text;

                        // Llamar al método para actualizar el producto, pasando el precio como decimal
                        int resultado = conexionSQLN.conSQLStockActualizar(productoIdSeleccionado, cantidad, precio, color, tipo, estilo, tela, tamaño);

                        if (resultado > 0)
                        {
                            MessageBox.Show("Producto actualizado correctamente.",
                                            "Information",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Information);


                            CargarProductos(); // Recargar productos para reflejar el cambio
                            LimpiarCampos();   // Limpiar los campos
                        }
                        else
                        {
                            MessageBox.Show("No se pudo actualizar el producto. Inténtalo de nuevo.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Por favor, ingresa un valor numérico válido para la casilla Precio.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, ingresa un valor numérico válido para la casilla Cantidad.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una fila antes de Actualizar un Producto.",
                                 "Advertencia",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Warning);
                return;
            }

        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void EliminarProducto()
        {
            if (productoIdSeleccionado > 0)
            {
                DialogResult confirmacion = MessageBox.Show("¿Estás seguro de que deseas eliminar este producto?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning); ;

                if (confirmacion == DialogResult.Yes)
                {
                    int resultado = conexionSQLN.conSQLStockEliminar(productoIdSeleccionado);

                    if (resultado > 0)
                    {
                        MessageBox.Show("Producto eliminado correctamente.",
                                            "Information",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Information);


                        CargarProductos(); // Recargar productos para reflejar el cambio
                        LimpiarCampos(); // Limpia los campos después de eliminar
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el producto. Inténtalo de nuevo.",
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una fila antes de Eliminar un Producto.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void dgb_AdministradorStock_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Verifica que haya filas seleccionadas
            if (dgb_AdministradorStock.SelectedRows.Count > 0)
            {
                // Obtén el valor de la celda que contiene el ID (por ejemplo, la columna 0)
                productoIdSeleccionado = Convert.ToInt32(dgb_AdministradorStock.SelectedRows[0].Cells["Id"].Value);

                // Carga los valores de las columnas en los TextBox correspondientes
                cbo_ProductoStock.Text = dgb_AdministradorStock.SelectedRows[0].Cells["Producto"].Value.ToString();
                cbo_EstiloStock.Text = dgb_AdministradorStock.SelectedRows[0].Cells["Estilo"].Value.ToString();
                cbo_TamañoStock.Text = dgb_AdministradorStock.SelectedRows[0].Cells["Tamaño"].Value.ToString();
                cbo_ColorStock.Text = dgb_AdministradorStock.SelectedRows[0].Cells["Color"].Value.ToString();
                cbo_TelaStock.Text = dgb_AdministradorStock.SelectedRows[0].Cells["Tela"].Value.ToString();
                txt_CantidadStock.Text = dgb_AdministradorStock.SelectedRows[0].Cells["Cantidad"].Value.ToString();
                txt_PrecioXUnidad.Text = dgb_AdministradorStock.SelectedRows[0].Cells["Precio"].Value.ToString();
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void AgregarPunto()
        {
            // Asumiendo que tu DataGridView se llama dgb_EmpleadoRegistro
            // y la columna con el valor se llama "Total".
            var colTotal = dgb_AdministradorStock.Columns["Precio"];

            // Formato "N0" mostrará separador de miles con la configuración regional del sistema.
            // Por ejemplo, si tu Windows usa "." como separador, verás "20.000".
            // Si tu Windows usa "," verás "20,000".
            colTotal.DefaultCellStyle.Format = "N0";
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_GestionCategorias_Click(object sender, EventArgs e)
        {
            using (var formCategorias = new MenuAdministradorCrearCategoria())
            {
                if (formCategorias.ShowDialog() == DialogResult.OK)
                {
                    // Recargar
                    CargarItemsComboBox();
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    }
}

