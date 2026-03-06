using DocumentFormat.OpenXml.Spreadsheet;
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
    public partial class MenuAdministradorEmpleado : Form
    {
        ConexionSQLN conexionSQLN = new ConexionSQLN();
        private int empleadoIdSeleccionado = 0; // Variable para almacenar el ID del producto seleccionado

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public MenuAdministradorEmpleado()
        {
            InitializeComponent();
            this.Load += MenuAdministradorEmpleado_Load;
            dgb_AdministradorEmpleado.RowHeaderMouseClick += dgb_AdministradorEmpleado_RowHeaderMouseClick;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void MenuAdministradorEmpleado_Load(object sender, EventArgs e)
        {
            CargarEmpleado();
            EstilizarDataGridView();
            ConfigurarAnchoColumnas();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void dgb_AdministradorEmpleado_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Asegurarte de que el clic fue en una fila válida
            if (e.RowIndex >= 0)
            {
                // Obtener la fila actual
                DataGridViewRow filaActual = dgb_AdministradorEmpleado.Rows[e.RowIndex];

                // ================================================
                // COLUMNA "SELECCIONAR" (CheckBox)
                // ================================================
                if (dgb_AdministradorEmpleado.Columns[e.ColumnIndex].Name == "btnSeleccionar")
                {
                    // 1) Desmarcar todos los demás CheckBoxes
                    foreach (DataGridViewRow row in dgb_AdministradorEmpleado.Rows)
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
                        empleadoIdSeleccionado = Convert.ToInt32(filaActual.Cells["Id"].Value);

                        txt_NombreEmpleado.Text = filaActual.Cells["Nombre"].Value.ToString();
                        txt_ApellidoEmpleado.Text = filaActual.Cells["Apellido"].Value.ToString();
                        txt_UsuarioEmpleado.Text = filaActual.Cells["Usuario"].Value.ToString();
                        txt_ContraseñaEmpleado.Text = filaActual.Cells["Contraseña"].Value.ToString();
                    }
                    else
                    {
                        // Si el usuario lo desmarcó, podrías limpiar los TextBox
                        empleadoIdSeleccionado = 0;
                        txt_NombreEmpleado.Clear();
                        txt_ApellidoEmpleado.Clear();
                        txt_UsuarioEmpleado.Clear();
                        txt_ContraseñaEmpleado.Clear();
                    }
                }
                // ================================================
                // COLUMNA "EDITAR"
                // ================================================
                else if (dgb_AdministradorEmpleado.Columns[e.ColumnIndex].Name == "btnActualizar")
                {
                    // Necesitamos el ID para actualizar
                    empleadoIdSeleccionado = Convert.ToInt32(filaActual.Cells["Id"].Value);

                    if (empleadoIdSeleccionado > 0)
                    {
                        ActualizarEmpleado();
                    }
                    else
                    {
                        MessageBox.Show("Por favor, seleccione un empleado primero antes de actualizarlo.");
                    }
                }
                // ================================================
                // COLUMNA "ELIMINAR"
                // ================================================
                else if (dgb_AdministradorEmpleado.Columns[e.ColumnIndex].Name == "btnEliminar")
                {
                    // Necesitamos el ID para eliminar
                    empleadoIdSeleccionado = Convert.ToInt32(filaActual.Cells["Id"].Value);

                    if (empleadoIdSeleccionado > 0)
                    {
                        EliminarEmpleado();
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

        private void LimpiarCampos()
        {
            empleadoIdSeleccionado = 0;
            txt_NombreEmpleado.Clear();
            txt_ApellidoEmpleado.Clear();
            txt_UsuarioEmpleado.Clear();
            txt_ContraseñaEmpleado.Clear();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void CargarEmpleado()
        {
            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                con.Open();
                string query = "SELECT * FROM MenuAdministradorEmpleado";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgb_AdministradorEmpleado.DataSource = dt;
            }

            // Ocultar la columna id_loginempleado
            if (dgb_AdministradorEmpleado.Columns.Contains("id_loginempleado"))
            {
                dgb_AdministradorEmpleado.Columns["id_loginempleado"].Visible = false;
            }

            if (dgb_AdministradorEmpleado.Columns.Contains("Id"))
            {
                dgb_AdministradorEmpleado.Columns["Id"].Visible = false;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_BuscarEmpleado_Click(object sender, EventArgs e)
        {
            // Construir la consulta SQL dinámica según los valores seleccionados
            StringBuilder queryBuilder = new StringBuilder("SELECT Id, Nombre, Apellido, Usuario, Contraseña ,FechaDeRegistro, FechaDeModificacion FROM MenuAdministradorEmpleado WHERE 1=1");

            if (!string.IsNullOrWhiteSpace(txt_NombreEmpleado.Text))
            {
                queryBuilder.Append(" AND Nombre = @Nombre");
            }
            if (!string.IsNullOrWhiteSpace(txt_ApellidoEmpleado.Text))
            {
                queryBuilder.Append(" AND Apellido = @Apellido");
            }
            if (!string.IsNullOrWhiteSpace(txt_UsuarioEmpleado.Text))
            {
                queryBuilder.Append(" AND Usuario = @Usuario");
            }
            if (!string.IsNullOrWhiteSpace(txt_ContraseñaEmpleado.Text))
            {
                queryBuilder.Append(" AND Contraseña = @Contraseña");
            }

            string query = queryBuilder.ToString();

            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Agregar los parámetros sólo si están presentes
                    if (!string.IsNullOrWhiteSpace(txt_NombreEmpleado.Text))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", txt_NombreEmpleado.Text);
                    }
                    if (!string.IsNullOrWhiteSpace(txt_ApellidoEmpleado.Text))
                    {
                        cmd.Parameters.AddWithValue("@Apellido", txt_ApellidoEmpleado.Text);
                    }
                    if (!string.IsNullOrWhiteSpace(txt_UsuarioEmpleado.Text))
                    {
                        cmd.Parameters.AddWithValue("@Usuario", txt_UsuarioEmpleado.Text);
                    }
                    if (!string.IsNullOrWhiteSpace(txt_ContraseñaEmpleado.Text))
                    {
                        cmd.Parameters.AddWithValue("@Contraseña", txt_ContraseñaEmpleado.Text);
                    }


                    // Ejecutar la consulta
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Verificar si hay resultados antes de asignar los datos
                    if (dt.Rows.Count > 0)
                    {
                        dgb_AdministradorEmpleado.DataSource = dt;
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron empleados con los criterios especificados.",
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
            dgb_AdministradorEmpleado.BorderStyle = BorderStyle.None;

            // Color uniforme para todas las filas
            dgb_AdministradorEmpleado.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(001, 74, 112);
            dgb_AdministradorEmpleado.DefaultCellStyle.ForeColor = System.Drawing.Color.White; // Color del texto

            // Bordes de celdas
            dgb_AdministradorEmpleado.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Color de fondo y texto para la selección
            dgb_AdministradorEmpleado.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(001, 50, 77);
            dgb_AdministradorEmpleado.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            // Color de fondo general
            dgb_AdministradorEmpleado.BackgroundColor = System.Drawing.Color.White;

            // Deshabilitar estilos visuales predeterminados
            dgb_AdministradorEmpleado.EnableHeadersVisualStyles = false;

            // Estilo del encabezado
            dgb_AdministradorEmpleado.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgb_AdministradorEmpleado.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(20, 25, 72);
            dgb_AdministradorEmpleado.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgb_AdministradorEmpleado.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Montserrat", 12, FontStyle.Bold);


            // Ajuste de altura de filas y encabezados
            dgb_AdministradorEmpleado.RowTemplate.Height = 40;
            dgb_AdministradorEmpleado.ColumnHeadersHeight = 50;

            // Ajuste de tamaño de las columnas
            dgb_AdministradorEmpleado.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Deshabilitar la posibilidad de agregar nuevas filas desde la interfaz
            dgb_AdministradorEmpleado.AllowUserToAddRows = false;

            // Deshabilitar el modo de selección múltiple
            dgb_AdministradorEmpleado.MultiSelect = false;

            // Ajustar el modo de selección
            dgb_AdministradorEmpleado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ConfigurarAnchoColumnas()
        {
            // Configurar las columnas que no tienen imágenes o botones con tamaños proporcionales
            dgb_AdministradorEmpleado.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorEmpleado.Columns["Nombre"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorEmpleado.Columns["Apellido"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorEmpleado.Columns["Usuario"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorEmpleado.Columns["Contraseña"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorEmpleado.Columns["FechaDeRegistro"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgb_AdministradorEmpleado.Columns["FechaDeModificacion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;


            dgb_AdministradorEmpleado.Columns["Id"].DisplayIndex = 0;
            dgb_AdministradorEmpleado.Columns["Nombre"].DisplayIndex = 1;
            dgb_AdministradorEmpleado.Columns["Apellido"].DisplayIndex = 2;
            dgb_AdministradorEmpleado.Columns["Usuario"].DisplayIndex = 3;
            dgb_AdministradorEmpleado.Columns["Contraseña"].DisplayIndex = 4;
            dgb_AdministradorEmpleado.Columns["FechaDeRegistro"].DisplayIndex = 5;
            dgb_AdministradorEmpleado.Columns["FechaDeModificacion"].DisplayIndex = 6;

            if (!dgb_AdministradorEmpleado.Columns.Contains("btnSeleccionar"))
            {
                DataGridViewCheckBoxColumn colSeleccionar = new DataGridViewCheckBoxColumn();
                colSeleccionar.Name = "btnSeleccionar";
                colSeleccionar.HeaderText = "Seleccionar";

                // Centrar el contenido de la celda (el check) y el encabezado
                colSeleccionar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colSeleccionar.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgb_AdministradorEmpleado.Columns.Add(colSeleccionar);
            }


            if (!dgb_AdministradorEmpleado.Columns.Contains("btnActualizar"))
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
                dgb_AdministradorEmpleado.Columns.Add(colActualizar);
            }

            if (!dgb_AdministradorEmpleado.Columns.Contains("btnEliminar"))
            {
                DataGridViewImageColumn colEliminar = new DataGridViewImageColumn
                {
                    Name = "btnEliminar",
                    HeaderText = "Eliminar",
                    Image = Image.FromFile("C:\\TheyClarity\\Proyecto Indumentaria Textil\\IndumentariaTextil\\archivos\\Iconos para el Proyecto\\icono-eliminar.png"), // Ruta al ícono
                };

                colEliminar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colEliminar.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgb_AdministradorEmpleado.Columns.Add(colEliminar);
            }

            // Hacer que las columnas de los botones también se adapten proporcionalmente
            dgb_AdministradorEmpleado.Columns["btnActualizar"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorEmpleado.Columns["btnEliminar"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgb_AdministradorEmpleado.Columns["btnActualizar"].DisplayIndex = 7;
            dgb_AdministradorEmpleado.Columns["btnEliminar"].DisplayIndex = 8;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_RegistrarEmpleado_Click(object sender, EventArgs e)
        {
            // Validar que todos los campos de texto estén llenos
            if (string.IsNullOrWhiteSpace(txt_NombreEmpleado.Text) ||
                string.IsNullOrWhiteSpace(txt_ApellidoEmpleado.Text) ||
                string.IsNullOrWhiteSpace(txt_UsuarioEmpleado.Text) ||
                string.IsNullOrWhiteSpace(txt_ContraseñaEmpleado.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios. Por favor, complétalos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Salir del método si la validación falla
            }

            string nombre = txt_NombreEmpleado.Text;
            string apellido = txt_ApellidoEmpleado.Text;
            string usuario = txt_UsuarioEmpleado.Text;
            string contraseña = txt_ContraseñaEmpleado.Text;

            // Verificar si el usuario ya existe
            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM MenuAdministradorEmpleado WHERE Usuario = @Usuario";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("El usuario ya está registrado. Por favor, utiliza otro nombre de usuario.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Salir del método si el usuario ya existe
                    }
                }
            }

            // Agregar el empleado si no existe
            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                con.Open();
                string query = "INSERT INTO MenuAdministradorEmpleado (Nombre, Apellido, Usuario, Contraseña, FechaDeRegistro) VALUES (@Nombre, @Apellido, @Usuario, @Contraseña, GETDATE())";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Apellido", apellido);
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    cmd.Parameters.AddWithValue("@Contraseña", contraseña);

                    int resultado = cmd.ExecuteNonQuery();

                    if (resultado > 0)
                    {
                        MessageBox.Show("Empleado registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarEmpleado(); // Recargar los datos
                    }
                    else
                    {
                        MessageBox.Show("No se pudo registrar el empleado. Intente nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ActualizarEmpleado()
        {
            if (empleadoIdSeleccionado > 0)
            {

                // Obtener los valores actuales de los TextBox
                string nombre = txt_NombreEmpleado.Text;
                string apellido = txt_ApellidoEmpleado.Text;
                string usuario = txt_UsuarioEmpleado.Text;
                string contraseña = txt_ContraseñaEmpleado.Text;

                // Verificar que los campos no estén vacíos
                if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) ||
                    string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contraseña))
                {
                    MessageBox.Show("Por favor, complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lógica de actualización usando los valores de los TextBox
                int resultado = conexionSQLN.conSQLEmpleadoActualizar(empleadoIdSeleccionado, nombre, apellido, usuario, contraseña);

                if (resultado > 0)
                {
                    MessageBox.Show("Empleado actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Recargar los datos del DataGridView con la nueva información
                    CargarEmpleado(); // Este método actualizará el DataGridView
                }
                else
                {
                    MessageBox.Show("No se pudo actualizar el empleado. Intente nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void EliminarEmpleado()
        {
            // Verificar que se haya seleccionado un empleado
            if (empleadoIdSeleccionado > 0)
            {
                DialogResult result = MessageBox.Show("¿Está seguro que desea eliminar este empleado?\nSe eliminarán también todas las ventas que haya realizado.",
                                                      "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
                    {
                        con.Open();

                        // 1) Obtener el Usuario (nombre de usuario) de la fila seleccionada
                        string usuarioEmpleado = "";
                        if (dgb_AdministradorEmpleado.SelectedRows.Count > 0)
                        {
                            usuarioEmpleado = dgb_AdministradorEmpleado.SelectedRows[0].Cells["Usuario"].Value.ToString();
                        }

                        // 2) Eliminar primero las ventas asociadas a ese usuario
                        string deleteVentas = "DELETE FROM MenuEmpleadoRegistroDeVenta WHERE Usuario = @Usuario";
                        using (SqlCommand cmdVentas = new SqlCommand(deleteVentas, con))
                        {
                            cmdVentas.Parameters.AddWithValue("@Usuario", usuarioEmpleado);
                            cmdVentas.ExecuteNonQuery();
                        }

                        // 3) Ahora eliminar el empleado
                        string deleteEmpleado = "DELETE FROM MenuAdministradorEmpleado WHERE Id = @Id";
                        using (SqlCommand cmdEmpleado = new SqlCommand(deleteEmpleado, con))
                        {
                            cmdEmpleado.Parameters.AddWithValue("@Id", empleadoIdSeleccionado);
                            int resultado = cmdEmpleado.ExecuteNonQuery();

                            if (resultado > 0)
                            {
                                MessageBox.Show("Empleado y sus ventas eliminadas correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                CargarEmpleado(); // Recargar los datos
                                LimpiarCampos(); // Limpiar los campos
                            }
                            else
                            {
                                MessageBox.Show("No se pudo eliminar el empleado. Intente nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un empleado para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void dgb_AdministradorEmpleado_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Verifica que haya filas seleccionadas
            if (dgb_AdministradorEmpleado.SelectedRows.Count > 0)
            {
                // Obtén el valor de la celda que contiene el ID (por ejemplo, la columna 0)
                empleadoIdSeleccionado = Convert.ToInt32(dgb_AdministradorEmpleado.SelectedRows[0].Cells["Id"].Value);

                // Carga los valores de las columnas en los TextBox correspondientes
                txt_NombreEmpleado.Text = dgb_AdministradorEmpleado.SelectedRows[0].Cells["Nombre"].Value.ToString();
                txt_ApellidoEmpleado.Text = dgb_AdministradorEmpleado.SelectedRows[0].Cells["Apellido"].Value.ToString();
                txt_UsuarioEmpleado.Text = dgb_AdministradorEmpleado.SelectedRows[0].Cells["Usuario"].Value.ToString();
                txt_ContraseñaEmpleado.Text = dgb_AdministradorEmpleado.SelectedRows[0].Cells["Contraseña"].Value.ToString();
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    }
}

