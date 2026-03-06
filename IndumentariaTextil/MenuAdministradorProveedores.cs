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
using Negocios;

namespace IndumentariaTextil
{
    public partial class MenuAdministradorProveedores : Form
    {
        ConexionSQLN conexionSQLN = new ConexionSQLN();
        private int productoIdSeleccionado = 0; // Variable para almacenar el ID del producto seleccionado

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public MenuAdministradorProveedores()
        {
            InitializeComponent();
            this.Load += MenuAdministradorProveedores_Load;
            //dgb_AdministradorProveedores.CellClick += dgb_AdministradorProveedores_CellClick; // Evento para cargar datos al hacer clic en el ID
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged; // Evento para la selección de fecha
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void MenuAdministradorProveedores_Load(object sender, EventArgs e)
        {
            CargarProveedores();
            EstilizarDataGridView();
            ConfigurarAnchoColumnas();
            AgregarPunto();
            dgb_AdministradorProveedores.RowHeaderMouseClick += dgb_AdministradorProveedores_RowHeaderMouseClick;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void dgb_AdministradorProveedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Asegurarte de que el clic fue en una fila válida
            if (e.RowIndex >= 0)
            {
                // Obtener la fila actual
                DataGridViewRow filaActual = dgb_AdministradorProveedores.Rows[e.RowIndex];

                // ================================================
                // COLUMNA "SELECCIONAR" (CheckBox)
                // ================================================
                if (dgb_AdministradorProveedores.Columns[e.ColumnIndex].Name == "btnSeleccionar")
                {
                    // 1) Desmarcar todos los demás CheckBoxes
                    foreach (DataGridViewRow row in dgb_AdministradorProveedores.Rows)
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

                        txt_RazonSocialProveedor.Text = filaActual.Cells["RazonSocial"].Value.ToString();
                        txt_DireccionProveedor.Text = filaActual.Cells["Direccion"].Value.ToString();
                        txt_CantidadProveedor.Text = filaActual.Cells["Cantidad"].Value.ToString();
                        txt_TelefonoProveedor.Text = filaActual.Cells["Telefono"].Value.ToString();
                        txt_DescripcionProveedor.Text = filaActual.Cells["Descripcion"].Value.ToString();
                        txt_PrecioProveedor.Text = filaActual.Cells["Precio"].Value.ToString();
                    }
                    else
                    {
                        // Si el usuario lo desmarcó, podrías limpiar los TextBox
                        productoIdSeleccionado = 0;
                        txt_RazonSocialProveedor.Clear();
                        txt_DireccionProveedor.Clear();
                        txt_CantidadProveedor.Clear();
                        txt_TelefonoProveedor.Clear();
                        txt_DescripcionProveedor.Clear();
                        txt_PrecioProveedor.Clear();
                    }
                }
                // ================================================
                // COLUMNA "EDITAR"
                // ================================================
                else if (dgb_AdministradorProveedores.Columns[e.ColumnIndex].Name == "btnActualizar")
                {
                    // Necesitamos el ID para actualizar
                    productoIdSeleccionado = Convert.ToInt32(filaActual.Cells["Id"].Value);

                    if (productoIdSeleccionado > 0)
                    {
                        ActualizarProveedor();
                    }
                    else
                    {
                        MessageBox.Show("Por favor, seleccione un Proveedor primero antes de actualizarlo.");
                    }
                }
                // ================================================
                // COLUMNA "ELIMINAR"
                // ================================================
                else if (dgb_AdministradorProveedores.Columns[e.ColumnIndex].Name == "btnEliminar")
                {
                    // Necesitamos el ID para eliminar
                    productoIdSeleccionado = Convert.ToInt32(filaActual.Cells["Id"].Value);

                    if (productoIdSeleccionado > 0)
                    {
                        EliminarProveedor();
                    }
                    else
                    {
                        MessageBox.Show("Por favor, seleccione un Proveedor primero antes de eliminarlo.");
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
        
        private void LimpiarCampos()
        {
            productoIdSeleccionado = 0;
            txt_CantidadProveedor.Clear();
            txt_PrecioProveedor.Clear();
            txt_DireccionProveedor.Clear();
            txt_RazonSocialProveedor.Clear();
            txt_TelefonoProveedor.Clear();
            txt_DescripcionProveedor.Clear();

            dateTimePicker1.Value = (DateTime.Now); // Restablecer el calendario a la fecha actual
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void CargarProveedores()
        {
            using (SqlConnection con = new SqlConnection("server= localhost; database= Indumentaria_Textil; integrated security= true"))
            {
                con.Open();
                string query = "SELECT Id, Fecha ,RazonSocial, Direccion, Telefono, Descripcion, Cantidad, Precio FROM MenuAdministradorProveedores";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgb_AdministradorProveedores.DataSource = dt;
            }

            if (dgb_AdministradorProveedores.Columns.Contains("Id"))
            {
                dgb_AdministradorProveedores.Columns["Id"].Visible = false;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_BuscarProveedor_Click(object sender, EventArgs e)
        {
            // Construir la consulta SQL dinámica según los valores seleccionados
            StringBuilder queryBuilder = new StringBuilder("SELECT Id, Fecha, RazonSocial, Direccion, Telefono, Descripcion, Cantidad, Precio FROM MenuAdministradorProveedores WHERE 1=1");

            if (!string.IsNullOrWhiteSpace(txt_RazonSocialProveedor.Text))
            {
                queryBuilder.Append(" AND RazonSocial = @RazonSocial");
            }
            if (!string.IsNullOrWhiteSpace(txt_DireccionProveedor.Text))
            {
                queryBuilder.Append(" AND Direccion = @Direccion");
            }
            if (!string.IsNullOrWhiteSpace(txt_TelefonoProveedor.Text))
            {
                queryBuilder.Append(" AND Telefono = @Telefono");
            }
            if (int.TryParse(txt_CantidadProveedor.Text, out int cantidaddeproductos))
            {
                queryBuilder.Append(" AND Cantidad >= @Cantidad");
            }
            if (decimal.TryParse(txt_PrecioProveedor.Text, out decimal precio))
            {
                queryBuilder.Append(" AND Precio >= @Precio");
            }

            string query = queryBuilder.ToString();

            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Agregar los parámetros sólo si están presentes
                    if (!string.IsNullOrWhiteSpace(txt_RazonSocialProveedor.Text))
                    {
                        cmd.Parameters.AddWithValue("@RazonSocial", txt_RazonSocialProveedor.Text);
                    }
                    if (!string.IsNullOrWhiteSpace(txt_DireccionProveedor.Text))
                    {
                        cmd.Parameters.AddWithValue("@Direccion", txt_DireccionProveedor.Text);
                    }
                    if (!string.IsNullOrWhiteSpace(txt_TelefonoProveedor.Text))
                    {
                        cmd.Parameters.AddWithValue("@Telefono", txt_TelefonoProveedor.Text);
                    }
                    if (!string.IsNullOrWhiteSpace(txt_DescripcionProveedor.Text))
                    {
                        cmd.Parameters.AddWithValue("@Descripcion", txt_DescripcionProveedor.Text);
                    }
                    if (precio > 0)
                    {
                        cmd.Parameters.AddWithValue("@Precio", precio);
                    }
                    if (cantidaddeproductos > 0)
                    {
                        cmd.Parameters.AddWithValue("@Cantidad", cantidaddeproductos);
                    }

                    // Ejecutar la consulta
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Verificar si hay resultados antes de asignar los datos
                    if (dt.Rows.Count > 0)
                    {
                        dgb_AdministradorProveedores.DataSource = dt;
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron Proveedores con los criterios especificados.",
                                        "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }

            // Limpiar los campos después de la búsqueda
            LimpiarCampos();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void EstilizarDataGridView()
        {
            // Quitar bordes externos
            dgb_AdministradorProveedores.BorderStyle = BorderStyle.None;

            // Color uniforme para todas las filas
            dgb_AdministradorProveedores.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(001, 74, 112);
            dgb_AdministradorProveedores.DefaultCellStyle.ForeColor = System.Drawing.Color.White; // Color del texto

            // Bordes de celdas
            dgb_AdministradorProveedores.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Color de fondo y texto para la selección
            dgb_AdministradorProveedores.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(001, 50, 77);
            dgb_AdministradorProveedores.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            // Color de fondo general
            dgb_AdministradorProveedores.BackgroundColor = System.Drawing.Color.White;

            // Deshabilitar estilos visuales predeterminados
            dgb_AdministradorProveedores.EnableHeadersVisualStyles = false;

            // Estilo del encabezado
            dgb_AdministradorProveedores.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgb_AdministradorProveedores.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(20, 25, 72);
            dgb_AdministradorProveedores.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgb_AdministradorProveedores.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Montserrat", 12, FontStyle.Bold);


            // Ajuste de altura de filas y encabezados
            dgb_AdministradorProveedores.RowTemplate.Height = 40;
            dgb_AdministradorProveedores.ColumnHeadersHeight = 50;

            // Ajuste de tamaño de las columnas
            dgb_AdministradorProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Deshabilitar la posibilidad de agregar nuevas filas desde la interfaz
            dgb_AdministradorProveedores.AllowUserToAddRows = false;

            // Deshabilitar el modo de selección múltiple
            dgb_AdministradorProveedores.MultiSelect = false;

            // Ajustar el modo de selección
            dgb_AdministradorProveedores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ConfigurarAnchoColumnas()
        {
            // Configurar las columnas que no tienen imágenes o botones con tamaños proporcionales
            dgb_AdministradorProveedores.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorProveedores.Columns["Fecha"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorProveedores.Columns["RazonSocial"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorProveedores.Columns["Direccion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorProveedores.Columns["Telefono"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorProveedores.Columns["Descripcion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorProveedores.Columns["Cantidad"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorProveedores.Columns["Precio"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Configurar las columnas que no tienen imágenes o botones con tamaños proporcionales
            dgb_AdministradorProveedores.Columns["Id"].DisplayIndex = 0;
            dgb_AdministradorProveedores.Columns["Fecha"].DisplayIndex = 1;
            dgb_AdministradorProveedores.Columns["RazonSocial"].DisplayIndex = 2;
            dgb_AdministradorProveedores.Columns["Direccion"].DisplayIndex = 3;
            dgb_AdministradorProveedores.Columns["Telefono"].DisplayIndex = 4;
            dgb_AdministradorProveedores.Columns["Descripcion"].DisplayIndex = 5;
            dgb_AdministradorProveedores.Columns["Cantidad"].DisplayIndex = 6;
            dgb_AdministradorProveedores.Columns["Precio"].DisplayIndex = 7;

            if(!dgb_AdministradorProveedores.Columns.Contains("btnSeleccionar"))
            {
                DataGridViewCheckBoxColumn colSeleccionar = new DataGridViewCheckBoxColumn();
                colSeleccionar.Name = "btnSeleccionar";
                colSeleccionar.HeaderText = "Seleccionar";

                // Centrar el contenido de la celda (el check) y el encabezado
                colSeleccionar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colSeleccionar.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgb_AdministradorProveedores.Columns.Add(colSeleccionar);
            }


            if (!dgb_AdministradorProveedores.Columns.Contains("btnActualizar"))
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
                dgb_AdministradorProveedores.Columns.Add(colActualizar);
            }

            if (!dgb_AdministradorProveedores.Columns.Contains("btnEliminar"))
            {
                DataGridViewImageColumn colEliminar = new DataGridViewImageColumn
                {
                    Name = "btnEliminar",
                    HeaderText = "Eliminar",
                    Image = Image.FromFile("C:\\TheyClarity\\Proyecto Indumentaria Textil\\IndumentariaTextil\\archivos\\Iconos para el Proyecto\\icono-eliminar.png"), // Ruta al ícono
                };

                colEliminar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colEliminar.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgb_AdministradorProveedores.Columns.Add(colEliminar);
            }

            // Hacer que las columnas de los botones también se adapten proporcionalmente
            dgb_AdministradorProveedores.Columns["btnActualizar"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorProveedores.Columns["btnEliminar"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgb_AdministradorProveedores.Columns["btnActualizar"].DisplayIndex = 8;
            dgb_AdministradorProveedores.Columns["btnEliminar"].DisplayIndex = 9;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_RegistrarProveedor_Click(object sender, EventArgs e)
        {
            // Obtener valores de los campos
            string direccion = txt_DireccionProveedor.Text.Trim();
            string razonsocial = txt_RazonSocialProveedor.Text.Trim();
            string telefono = txt_TelefonoProveedor.Text.Trim();
            string descripcion = txt_DescripcionProveedor.Text.Trim();
            DateTime fechaentrega = dateTimePicker1.Value;

            // Variables para validar valores numéricos
            int cantidaddeproductos;
            decimal precio;

            // Validar que todos los campos estén llenos
            if (string.IsNullOrEmpty(direccion) ||
                string.IsNullOrEmpty(razonsocial) ||
                string.IsNullOrEmpty(telefono) ||
                string.IsNullOrEmpty(descripcion))
               
            {
                MessageBox.Show("Por favor, completa todos los campos antes de registrar un Proveedor.", "Campos Obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Terminar el método si algún campo está vacío
            }

            // Validar los campos numéricos
            if (!int.TryParse(txt_CantidadProveedor.Text.Trim(), out cantidaddeproductos))
            {
                MessageBox.Show("Por favor, ingresa un valor numérico válido para la cantidad de productos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txt_PrecioProveedor.Text.Trim(), out precio))
            {
                MessageBox.Show("Por favor, ingresa un valor numérico válido para el Precio de los productos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar si el proveedor ya existe en el DataGridView
            foreach (DataGridViewRow row in dgb_AdministradorProveedores.Rows)
            {
                if (row.Cells["RazonSocial"].Value?.ToString() == razonsocial &&
                    row.Cells["Telefono"].Value?.ToString() == telefono &&
                    row.Cells["Direccion"].Value?.ToString() == direccion)

                {
                    MessageBox.Show("Este Proveedor ya está registrado con los mismos datos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Verificar si el proveedor ya existe en la base de datos
            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM MenuAdministradorProveedores WHERE Cantidad = @Cantidad AND Precio = @Precio AND Telefono = @Telefono AND Direccion = @Direccion AND RazonSocial = @RazonSocial AND Fecha = @Fecha AND Descripcion = @Descripcion";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Cantidad", cantidaddeproductos);
                    cmd.Parameters.AddWithValue("@Precio", precio);
                    cmd.Parameters.AddWithValue("@Telefono", telefono);
                    cmd.Parameters.AddWithValue("@Direccion", direccion);
                    cmd.Parameters.AddWithValue("@RazonSocial", razonsocial);
                    cmd.Parameters.AddWithValue("@Fecha", fechaentrega);
                    cmd.Parameters.AddWithValue("@Descripcion", descripcion);

                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Este Proveedor ya existe en la base de datos. Modifica alguno de los valores o actualiza el existente.",
                                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            // Llamar al método para agregar el proveedor
            int resultado = conexionSQLN.conSQLProveedorAgregar(razonsocial, cantidaddeproductos, descripcion, precio, telefono, direccion, fechaentrega);

            if (resultado > 0)
            {
                MessageBox.Show("Proveedor registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarProveedores(); // Actualizar la lista de proveedores
                LimpiarCampos(); // Limpiar los campos después de un registro exitoso
            }
            else
            {
                MessageBox.Show("No se pudo registrar el Proveedor. Inténtalo de nuevo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ActualizarProveedor()
        {
            if (productoIdSeleccionado > 0)
            {
                string direccion = txt_DireccionProveedor.Text;
                string razonsocial = txt_RazonSocialProveedor.Text;
                string telefono = txt_TelefonoProveedor.Text;
                string descripcion = txt_DescripcionProveedor.Text;
                DateTime fechaentrega = dateTimePicker1.Value; // Usar la fecha seleccionada en el calendario

                // Convertir el texto de txt_StockProveedor a entero
                if (int.TryParse(txt_CantidadProveedor.Text, out int cantidaddeproductos))
                {
                    // Convertir el texto de txt_PrecioProveedor a decimal
                    if (decimal.TryParse(txt_PrecioProveedor.Text, out decimal precio))
                    {
                        // Llamar al método para actualizar el proveedor
                        int resultado = conexionSQLN.conSQLProveedorActualizar(
                            productoIdSeleccionado, // ID del proveedor a actualizar
                            razonsocial,
                            cantidaddeproductos,
                            descripcion,
                            precio,
                            telefono,
                            direccion,
                            fechaentrega
                        );

                        if (resultado > 0)
                        {
                            MessageBox.Show("Proveedor actualizado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarProveedores(); // Recargar proveedores para reflejar el cambio
                        }
                        else
                        {
                            MessageBox.Show("No se pudo actualizar el Proveedor. Por favor Inténtalo de nuevo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Por favor, ingresa un valor numérico válido para la casilla Precio.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, ingresa un valor numérico válido para la casilla Cantidad.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un Proveedor para actualizar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void EliminarProveedor()
        {
            if (productoIdSeleccionado > 0)
            {
                DialogResult confirmacion = MessageBox.Show("¿Estás seguro de que deseas eliminar este Proveedor?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmacion == DialogResult.Yes)
                {
                    int resultado = conexionSQLN.conSQLProveedorEliminar(productoIdSeleccionado);

                    if (resultado > 0)
                    {
                        MessageBox.Show("Proveedor eliminado correctamente.", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarProveedores(); // Recargar productos para reflejar el cambio
                        LimpiarCampos(); // Limpia los campos después de eliminar
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el Proveedor. Por favor inténtalo de nuevo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecciona un Proveedor para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            // Actualizar una variable que almacene la fecha seleccionada
            DateTime fechaSeleccionada = dateTimePicker1.Value;
            // Opcional: podrías mostrar la fecha seleccionada en un TextBox o Label
            dateTimePicker1.Text = fechaSeleccionada.ToShortDateString();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void dgb_AdministradorProveedores_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Verifica que haya filas seleccionadas
            if (dgb_AdministradorProveedores.SelectedRows.Count > 0)
            {
                // Obtén el valor de la celda que contiene el ID (por ejemplo, la columna 0)
                productoIdSeleccionado = Convert.ToInt32(dgb_AdministradorProveedores.SelectedRows[0].Cells["Id"].Value);

                // Carga los valores de las columnas en los TextBox correspondientes
                txt_RazonSocialProveedor.Text = dgb_AdministradorProveedores.SelectedRows[0].Cells["RazonSocial"].Value.ToString();
                txt_DireccionProveedor.Text = dgb_AdministradorProveedores.SelectedRows[0].Cells["Direccion"].Value.ToString();
                txt_CantidadProveedor.Text = dgb_AdministradorProveedores.SelectedRows[0].Cells["Cantidad"].Value.ToString();
                txt_TelefonoProveedor.Text = dgb_AdministradorProveedores.SelectedRows[0].Cells["Telefono"].Value.ToString();
                txt_DescripcionProveedor.Text = dgb_AdministradorProveedores.SelectedRows[0].Cells["Descripcion"].Value.ToString();
                txt_PrecioProveedor.Text = dgb_AdministradorProveedores.SelectedRows[0].Cells["Precio"].Value.ToString();
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void AgregarPunto()
        {
            // Asumiendo que tu DataGridView se llama dgb_EmpleadoRegistro
            // y la columna con el valor se llama "Total".
            var colTotal = dgb_AdministradorProveedores.Columns["Precio"];

            // Formato "N0" mostrará separador de miles con la configuración regional del sistema.
            // Por ejemplo, si tu Windows usa "." como separador, verás "20.000".
            // Si tu Windows usa "," verás "20,000".
            colTotal.DefaultCellStyle.Format = "N0";
        }
    }
}
