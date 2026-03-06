using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using Negocios;
using System.IO; // <-- Asegúrate de tener esta línea

namespace IndumentariaTextil
{
    public partial class MenuEmpleadoRegistroDeVenta : Form
    {
        ConexionSQLN conexionSQLN = new ConexionSQLN();
        private string nombreUsuario;
        private List<DetalleCarrito> carrito = new List<DetalleCarrito>();


        public MenuEmpleadoRegistroDeVenta(string nombreUsuario)
        {
            InitializeComponent();
            this.nombreUsuario = nombreUsuario; // Almacena el nombre del usuario autenticado
            this.Load += MenuEmpleadoRegistroDeVenta_Load;   
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void MenuEmpleadoRegistroDeVenta_Load(object sender, EventArgs e)
        {
            EstilizarDataGridView();
            ConfigurarAnchoColumnas();
            AgregarPunto();
            CargarDatosDesdeStock();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_AgregarCompra_Click(object sender, EventArgs e)
        {
            // 1) Validar campos
            if (string.IsNullOrWhiteSpace(cbo_ProductosRegistro.Text) ||
                string.IsNullOrWhiteSpace(cbo_TamañoRegistro.Text) ||
                string.IsNullOrWhiteSpace(cbo_EstiloRegistro.Text) ||
                string.IsNullOrWhiteSpace(cbo_TelaRegistro.Text) ||
                string.IsNullOrWhiteSpace(cbo_ColorRegistro.Text) ||
                string.IsNullOrWhiteSpace(txt_CantidadRegistro.Text))
            {
                MessageBox.Show("Por favor, selecciona todos los campos antes de agregar.",
                                "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txt_CantidadRegistro.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Por favor, seleccione una cantidad valida.", "Cantidad invalida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar stock disponible antes de agregar
            int stockDisponible = 0;
            int.TryParse(lbl_StockDisponible.Text.Replace("Stock Disponible:", "").Trim(), out stockDisponible);

            if (cantidad > stockDisponible)
            {
                MessageBox.Show($"No hay suficiente stock disponible.\nStock actual: {stockDisponible}\nCantidad solicitada: {cantidad}",
                                "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2) Obtener el precio unitario
            string producto = cbo_ProductosRegistro.Text;
            string tamaño = cbo_TamañoRegistro.Text;
            string estilo = cbo_EstiloRegistro.Text;
            string tela = cbo_TelaRegistro.Text;
            string color = cbo_ColorRegistro.Text;

            decimal precioUnitario = conexionSQLN.conSQLPrecio(producto, tamaño, estilo, tela, color);
            if (precioUnitario < 0)
            {
                MessageBox.Show("No se pudo obtener el precio del producto.");
                return;
            }

            // 3) Calcular subtotal
            decimal subtotal = precioUnitario * cantidad;

            // 4) Crear el objeto DetalleCarrito
            var detalle = new DetalleCarrito
            {
                Producto = producto,
                Tamaño = tamaño,
                Estilo = estilo,
                Color = color,
                Tela = tela,
                Cantidad = cantidad,
                Total = subtotal
            };

            // 5) Agregar al carrito
            carrito.Add(detalle);

            // 6) Actualizar la grilla
            dgb_EmpleadoRegistro.DataSource = null;
            dgb_EmpleadoRegistro.DataSource = carrito;

            // 7) Actualizar total general
            ActualizarTotalGeneral();

            // 8) Actualizar stock visual restante
            ActualizarStockDisponible();

            // 9) Limpiar campos
            LimpiarCampos();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void LimpiarCampos()
        {
            cbo_ProductosRegistro.SelectedIndex = -1;
            cbo_TamañoRegistro.SelectedIndex = -1;
           
            cbo_EstiloRegistro.SelectedIndex = -1;
            cbo_TelaRegistro.SelectedIndex = -1;
            cbo_ColorRegistro.SelectedIndex = -1;
           
            txt_CantidadRegistro.Clear();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ActualizarTotalVenta()
        {
            // Validar que la cantidad seleccionada sea válida
            if (!int.TryParse(txt_CantidadRegistro.Text, out int cantidadseleccionada) || cantidadseleccionada <= 0)
            {
                lbl_PrecioUnitario.Text = "$0.00";
                return;
            }

            // Obtener los valores de los filtros
            string producto = cbo_ProductosRegistro.Text;
            string tamaño = cbo_TamañoRegistro.Text;
            string estilo = cbo_EstiloRegistro.Text;
            string tela = cbo_TelaRegistro.Text;
            string color = cbo_ColorRegistro.Text;
          

            // Obtener el precio unitario del producto seleccionado
            decimal precioUnitario = conexionSQLN.conSQLPrecio(producto, tamaño, estilo, tela, color);

            if (precioUnitario == -1)
            {
                lbl_PrecioUnitario.Text = "$0.00";
                return;
            }

            // Calcular el total
            decimal totalventa = cantidadseleccionada * precioUnitario;

            // Mostrar el total en el Label
            lbl_PrecioUnitario.Text = $"${totalventa:F2}";
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void EstilizarDataGridView()
        {
            // Quitar bordes externos
            dgb_EmpleadoRegistro.BorderStyle = BorderStyle.None;

            // Color uniforme para todas las filas
            dgb_EmpleadoRegistro.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(001, 74, 112);
            dgb_EmpleadoRegistro.DefaultCellStyle.ForeColor = Color.White; // Color del texto

            // Bordes de celdas
            dgb_EmpleadoRegistro.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Color de fondo y texto para la selección
            dgb_EmpleadoRegistro.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(001, 50, 77);
            dgb_EmpleadoRegistro.DefaultCellStyle.SelectionForeColor = Color.White;

            // Color de fondo general
            dgb_EmpleadoRegistro.BackgroundColor = Color.White;

            // Deshabilitar estilos visuales predeterminados
            dgb_EmpleadoRegistro.EnableHeadersVisualStyles = false;

            // Estilo del encabezado
            dgb_EmpleadoRegistro.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgb_EmpleadoRegistro.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(20, 25, 72);
            dgb_EmpleadoRegistro.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgb_EmpleadoRegistro.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Montserrat", 12, FontStyle.Bold);


            // Ajuste de altura de filas y encabezados
            dgb_EmpleadoRegistro.RowTemplate.Height = 40;
            dgb_EmpleadoRegistro.ColumnHeadersHeight = 50;

            // Ajuste de tamaño de las columnas
            dgb_EmpleadoRegistro.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Deshabilitar la posibilidad de agregar nuevas filas desde la interfaz
            dgb_EmpleadoRegistro.AllowUserToAddRows = false;

            // Deshabilitar el modo de selección múltiple
            dgb_EmpleadoRegistro.MultiSelect = false;

            // Ajustar el modo de selección
            dgb_EmpleadoRegistro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ConfigurarAnchoColumnas()
        {
            if (dgb_EmpleadoRegistro.Columns.Contains("Id"))
            {
                dgb_EmpleadoRegistro.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                //dgb_EmpleadoRegistro.Columns["Id"].DisplayIndex = 0;
            }

            if (dgb_EmpleadoRegistro.Columns.Contains("Usuario"))
            {
                dgb_EmpleadoRegistro.Columns["Usuario"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                //dgb_EmpleadoRegistro.Columns["Usuario"].DisplayIndex = 1;
            }

            if (dgb_EmpleadoRegistro.Columns.Contains("Producto"))
            {
                dgb_EmpleadoRegistro.Columns["Producto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                //dgb_EmpleadoRegistro.Columns["Producto"].DisplayIndex = 2;
            }

            if (dgb_EmpleadoRegistro.Columns.Contains("Tamaño"))
            {
                dgb_EmpleadoRegistro.Columns["Tamaño"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                //dgb_EmpleadoRegistro.Columns["Tamaño"].DisplayIndex = 3;
            }

            if (dgb_EmpleadoRegistro.Columns.Contains("Estilo"))
            {
                dgb_EmpleadoRegistro.Columns["Estilo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                //    dgb_EmpleadoRegistro.Columns["Estilo"].DisplayIndex = 4;
                //}

                if (dgb_EmpleadoRegistro.Columns.Contains("Tela"))
                {
                    dgb_EmpleadoRegistro.Columns["Tela"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    //dgb_EmpleadoRegistro.Columns["Tela"].DisplayIndex = 5;
                }

                if (dgb_EmpleadoRegistro.Columns.Contains("Color"))
                {
                    dgb_EmpleadoRegistro.Columns["Color"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    //dgb_EmpleadoRegistro.Columns["Color"].DisplayIndex = 6;
                }

                if (dgb_EmpleadoRegistro.Columns.Contains("Cantidad"))
                {
                    dgb_EmpleadoRegistro.Columns["Cantidad"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    //dgb_EmpleadoRegistro.Columns["Cantidad"].DisplayIndex = 7;
                }

                if (dgb_EmpleadoRegistro.Columns.Contains("Pago"))
                {
                    dgb_EmpleadoRegistro.Columns["Pago"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    //dgb_EmpleadoRegistro.Columns["Pago"].DisplayIndex = 8;
                }

                if (dgb_EmpleadoRegistro.Columns.Contains("Fecha"))
                {
                    dgb_EmpleadoRegistro.Columns["Fecha"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    //dgb_EmpleadoRegistro.Columns["Fecha"].DisplayIndex = 9;
                }

                if (dgb_EmpleadoRegistro.Columns.Contains("Total"))
                {
                    dgb_EmpleadoRegistro.Columns["Total"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    //dgb_EmpleadoRegistro.Columns["Total"].DisplayIndex = 10;
                }

                if (!dgb_EmpleadoRegistro.Columns.Contains("btnSeleccionar"))
                {
                    DataGridViewCheckBoxColumn colSeleccionar = new DataGridViewCheckBoxColumn();
                    colSeleccionar.Name = "btnSeleccionar";
                    colSeleccionar.HeaderText = "Seleccionar";

                    // Centrar el contenido de la celda (el check) y el encabezado
                    colSeleccionar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    colSeleccionar.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgb_EmpleadoRegistro.Columns.Add(colSeleccionar);
                }


                if (!dgb_EmpleadoRegistro.Columns.Contains("btnActualizar"))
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
                    dgb_EmpleadoRegistro.Columns.Add(colActualizar);
                }

                if (!dgb_EmpleadoRegistro.Columns.Contains("btnEliminar"))
                {
                    DataGridViewImageColumn colEliminar = new DataGridViewImageColumn
                    {
                        Name = "btnEliminar",
                        HeaderText = "Eliminar",
                        Image = Image.FromFile("C:\\TheyClarity\\Proyecto Indumentaria Textil\\IndumentariaTextil\\archivos\\Iconos para el Proyecto\\icono-eliminar.png"), // Ruta al ícono
                    };

                    colEliminar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    colEliminar.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgb_EmpleadoRegistro.Columns.Add(colEliminar);
                }

                if (dgb_EmpleadoRegistro.Columns.Contains("btnActualizar"))
                {
                    if (dgb_EmpleadoRegistro.Columns.Count > 11)  // Verifica que exista el índice 11
                    {
                        dgb_EmpleadoRegistro.Columns["btnActualizar"].DisplayIndex = 11;
                    }
                }

                if (dgb_EmpleadoRegistro.Columns.Contains("btnEliminar"))
                {
                    if (dgb_EmpleadoRegistro.Columns.Count > 11)  // Verifica que exista el índice 11
                    {
                        dgb_EmpleadoRegistro.Columns["btnEliminar"].DisplayIndex = 11;
                    }
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void cbo_ProductosRegistro_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarTotalVenta();
            ActualizarStockDisponible();
        }

        private void cbo_TamañoRegistro_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarTotalVenta();
            ActualizarStockDisponible();
        }

        private void cbo_EstiloRegistro_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarTotalVenta();
            ActualizarStockDisponible();
        }

        private void cbo_TelaRegistro_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarTotalVenta();
            ActualizarStockDisponible();

        }

        private void cbo_ColorRegistro_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarTotalVenta();
            ActualizarStockDisponible();
        }

        private void txt_CantidadRegistro_TextChanged(object sender, EventArgs e)
        {
            ActualizarTotalVenta();
            ActualizarStockDisponible();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void dgb_EmpleadoRegistro_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Configuración inicial del DataGridView
            dgb_EmpleadoRegistro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgb_EmpleadoRegistro.MultiSelect = true;

            if (e.RowIndex >= 0)
            {
                if (dgb_EmpleadoRegistro.Columns[e.ColumnIndex].Name == "btnEliminar")
                {
                    carrito.RemoveAt(e.RowIndex);
                    dgb_EmpleadoRegistro.DataSource = null;
                    dgb_EmpleadoRegistro.DataSource = carrito;
                }
                else if (dgb_EmpleadoRegistro.Columns[e.ColumnIndex].Name == "btnEditar")
                {
                    // Obtener producto actual
                    var producto = carrito[e.RowIndex];

                    // Cargarlo a los controles para modificarlo
                    cbo_ProductosRegistro.Text = producto.Producto;
                    cbo_TamañoRegistro.Text = producto.Tamaño;
                    cbo_EstiloRegistro.Text = producto.Estilo;
                    cbo_ColorRegistro.Text = producto.Color;
                    cbo_TelaRegistro.Text = producto.Tela;
                    txt_CantidadRegistro.Text = producto.Cantidad.ToString();

                    // Removerlo temporalmente para que se vuelva a guardar con los cambios
                    carrito.RemoveAt(e.RowIndex);
                    dgb_EmpleadoRegistro.DataSource = null;
                    dgb_EmpleadoRegistro.DataSource = carrito;
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public class DetalleCarrito
        {
            public string Producto { get; set; }
            public string Tamaño { get; set; }
            public string Estilo { get; set; }
            public string Color { get; set; }
            public string Tela { get; set; }
            public int Cantidad { get; set; }
            public decimal Total { get; set; }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_FinalizarVenta_Click(object sender, EventArgs e)
        {
            if (carrito.Count == 0)
            {
                MessageBox.Show("El carrito está vacío. Agrega productos antes de finalizar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textbox_Cliente.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre del cliente antes de finalizar la venta.", "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar método de pago
            if (!radiobtn_Efectivo.Checked && !radiobtn_Transferencia.Checked && !radiobtn_Mixto.Checked)
            {
                MessageBox.Show("Debe seleccionar un método de pago antes de finalizar la venta.", "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar campos de pago según la opción elegida
            if (radiobtn_Efectivo.Checked)
            {
                if (string.IsNullOrWhiteSpace(txt_Efectivo.Text) || !decimal.TryParse(txt_Efectivo.Text, out decimal efectivo) || efectivo <= 0)
                {
                    MessageBox.Show("Debe ingresar el monto entregado en efectivo.", "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (radiobtn_Transferencia.Checked)
            {
                if (string.IsNullOrWhiteSpace(txt_Transferencia.Text) || !decimal.TryParse(txt_Transferencia.Text, out decimal transferencia) || transferencia <= 0)
                {
                    MessageBox.Show("Debe ingresar el monto entregado por transferencia.", "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (radiobtn_Mixto.Checked)
            {
                bool efectivoOK = decimal.TryParse(txt_Efectivo.Text, out decimal efectivo);
                bool transferenciaOK = decimal.TryParse(txt_Transferencia.Text, out decimal transferencia);

                if (!efectivoOK || efectivo <= 0)
                {
                    MessageBox.Show("Debe ingresar el monto entregado en efectivo.", "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!transferenciaOK || transferencia <= 0)
                {
                    MessageBox.Show("Debe ingresar el monto entregado por transferencia.", "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // 👉 ACA VA ESTA PARTE 👇
            string faltaPagarTexto = lbl_FaltaPagar.Text.Replace("$", "").Trim();

            if (decimal.TryParse(faltaPagarTexto, out decimal faltaPagar) && faltaPagar > 0)
            {
                MessageBox.Show($"Faltan pagar ${faltaPagar:N2}. No se puede finalizar la venta hasta completar el pago.",
                                "Pago incompleto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // === Aquí sigue tu código original (Stock y Factura) ===

            foreach (var item in carrito)
            {
                int resultadoStock = conexionSQLN.conSQLStockRestar(
                    item.Producto, item.Tamaño, item.Estilo, item.Tela,
                    item.Cantidad, item.Color);

                if (resultadoStock <= 0)
                {
                    MessageBox.Show($"No hay stock suficiente de {item.Producto} - {item.Color}.");
                    return;
                }

                DateTime fechaventa = DateTime.Now;
                decimal totalItem = item.Total;

                string tipoPago = "";
                if (radiobtn_Efectivo.Checked)
                    tipoPago = "Efectivo";
                else if (radiobtn_Transferencia.Checked)
                    tipoPago = "Transferencia";
                else if (radiobtn_Mixto.Checked)
                    tipoPago = "Mixto";

                int resultadoCompra = conexionSQLN.conSQLComprarEmpleado(
                    item.Producto, item.Tamaño, item.Estilo, item.Tela,
                    fechaventa, totalItem, item.Cantidad, item.Color, nombreUsuario, tipoPago);

                if (resultadoCompra <= 0)
                {
                    MessageBox.Show($"Error al registrar la compra de {item.Producto}.");
                    return;
                }
            }

            string rutaPlantilla = @"C:\TheyClarity\Proyecto Indumentaria Textil\IndumentariaTextil\archivos\FacturaEmpleado.xlsx";

            if (!File.Exists(rutaPlantilla))
            {
                MessageBox.Show("La plantilla de Excel no se encuentra.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var workbook = new XLWorkbook(rutaPlantilla))
            {
                var worksheet = workbook.Worksheet("Factura");

                worksheet.Cell("C3").Value = textbox_Cliente.Text;
                worksheet.Cell("C2").Value = DateTime.Now.ToString("dd-MM-yyyy");

                int headerEndRow = 6;
                int footStartRowOriginal = 8;

                int filasDatos = dgb_EmpleadoRegistro.Rows.Count;
                int dataStartRow = headerEndRow + 1;
                int dataEndRow = dataStartRow + filasDatos - 1;
                int rowWhereWeWantFoot = dataEndRow + 2;

                int totalRowsToInsert = rowWhereWeWantFoot - footStartRowOriginal;
                if (totalRowsToInsert < 0) totalRowsToInsert = 0;

                if (totalRowsToInsert > 0)
                    worksheet.Row(footStartRowOriginal).InsertRowsAbove(totalRowsToInsert);

                int nuevaFilaFooter = footStartRowOriginal + totalRowsToInsert;

                string tipoPagoFinal = radiobtn_Efectivo.Checked ? "Efectivo" :
                                       radiobtn_Transferencia.Checked ? "Transferencia" : "Mixto";

                for (int i = 0; i < filasDatos; i++)
                {
                    var fila = dgb_EmpleadoRegistro.Rows[i];

                    worksheet.Cell(dataStartRow + i, 1).Value = fila.Cells["Producto"].Value?.ToString() ?? "";
                    worksheet.Cell(dataStartRow + i, 2).Value = fila.Cells["Cantidad"].Value?.ToString() ?? "";
                    worksheet.Cell(dataStartRow + i, 3).Value = tipoPagoFinal;
                    worksheet.Cell(dataStartRow + i, 4).Value = fila.Cells["Total"].Value?.ToString() ?? "";

                    for (int col = 1; col <= 4; col++)
                    {
                        worksheet.Cell(dataStartRow + i, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }
                }

                decimal sumaTotal = carrito.Sum(r => r.Total);
                decimal sumaCantidad = carrito.Sum(r => r.Cantidad);

                worksheet.Cell(nuevaFilaFooter, 4).Value = sumaTotal;
                worksheet.Cell(nuevaFilaFooter, 2).Value = sumaCantidad;

                if (filasDatos > 0)
                {
                    int lastDataRow = dataStartRow + filasDatos - 1;
                    var rangeDatos = worksheet.Range(dataStartRow, 1, lastDataRow, 4);
                    rangeDatos.Style.Font.FontSize = 14;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    FileName = "Factura " + DateTime.Now.ToString("dd-MM-yyyy") + ".xlsx"
                };
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    workbook.SaveAs(saveFileDialog.FileName);
                    MessageBox.Show("Factura generada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            carrito.Clear();
            dgb_EmpleadoRegistro.DataSource = null;
            lbl_PrecioUnitario.Text = "$0.00";

            // Buscar el formulario LoginSelector abierto y actualizar gráfico
            LoginSelector loginSelector = Application.OpenForms.OfType<LoginSelector>().FirstOrDefault();
            if (loginSelector != null)
            {
                loginSelector.ActualizarGraficoProductosMasVendidos();
            }

            MessageBox.Show("Venta finalizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void AgregarPunto() 
        {
            //// Asumiendo que tu DataGridView se llama dgb_EmpleadoRegistro
            //// y la columna con el valor se llama "Total".
            //var colTotal = dgb_EmpleadoRegistro.Columns["Total"];

            //// Formato "N0" mostrará separador de miles con la configuración regional del sistema.
            //// Por ejemplo, si tu Windows usa "." como separador, verás "20.000".
            //// Si tu Windows usa "," verás "20,000".
            //colTotal.DefaultCellStyle.Format = "N0";

            if (dgb_EmpleadoRegistro.Columns.Contains("Total"))
            {
                var colTotal = dgb_EmpleadoRegistro.Columns["Total"];
                colTotal.DefaultCellStyle.Format = "N0"; // separador de miles
            }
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

                cbo_ProductosRegistro.Items.Clear();
                cbo_EstiloRegistro.Items.Clear();
                cbo_TamañoRegistro.Items.Clear();
                cbo_ColorRegistro.Items.Clear();
                cbo_TelaRegistro.Items.Clear();

                cbo_ProductosRegistro.Items.AddRange(productos.ToArray());
                cbo_EstiloRegistro.Items.AddRange(estilos.ToArray());
                cbo_TamañoRegistro.Items.AddRange(tamaños.ToArray());
                cbo_ColorRegistro.Items.AddRange(colores.ToArray());
                cbo_TelaRegistro.Items.AddRange(telas.ToArray());
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        
        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            // Obtener el formulario principal usando Owner
            LoginSelector loginselector = (LoginSelector)this.Owner;
            if (loginselector != null)
            {
                string nombreUsuario = loginselector.NombreUsuarioEmpleado;
                MenuHistorialEmpleado menuRegistro = new MenuHistorialEmpleado(nombreUsuario);
                menuRegistro.Owner = loginselector;
                loginselector.CargarFormularioEnPanel(menuRegistro);
            }
            else
            {
                MessageBox.Show("No se pudo volver al menú de registro de venta.");
            }
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                CargarVentaEnTabla(); // Tu método para agregar al DataGridView
                return true; // evita que se haga otra acción por defecto
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void CargarVentaEnTabla()
        {
            string producto = cbo_ProductosRegistro.Text;
            string tamaño = cbo_TamañoRegistro.Text;
            string estilo = cbo_EstiloRegistro.Text;
            string color = cbo_ColorRegistro.Text;
            string tela = cbo_TelaRegistro.Text;

            if (!int.TryParse(txt_CantidadRegistro.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Por favor, seleccione una cantidad válida.", "Cantidad inválida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar stock disponible antes de cargar a la tabla
            int stockDisponible = 0;
            int.TryParse(lbl_StockDisponible.Text.Replace("Stock Disponible:", "").Trim(), out stockDisponible);

            if (cantidad > stockDisponible)
            {
                MessageBox.Show($"No hay suficiente stock disponible","",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal precio = conexionSQLN.conSQLPrecio(producto, tamaño, estilo, tela, color);
            decimal total = precio * cantidad;

            carrito.Add(new DetalleCarrito
            {
                Producto = producto,
                Tamaño = tamaño,
                Estilo = estilo,
                Tela = tela,
                Color = color,
                Cantidad = cantidad,
                Total = total
            });

            dgb_EmpleadoRegistro.DataSource = null;
            dgb_EmpleadoRegistro.DataSource = carrito;

            ActualizarTotalGeneral();
            ActualizarStockDisponible();
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ActualizarCamposPago()
        {
            if (radiobtn_Efectivo.Checked)
            {
                txt_Efectivo.Enabled = true;
                txt_Transferencia.Enabled = false;
                txt_Efectivo.Text = "";
                txt_Transferencia.Text = "";
            }
            else if (radiobtn_Transferencia.Checked)
            {
                txt_Efectivo.Enabled = false;
                txt_Transferencia.Enabled = true;
                txt_Efectivo.Text = "";
                txt_Transferencia.Text = "";
            }
            else if (radiobtn_Mixto.Checked)
            {
                txt_Efectivo.Enabled = true;
                txt_Transferencia.Enabled = true;
                txt_Efectivo.Text = "";
                txt_Transferencia.Text = "";
            }

            CalcularFaltaPagar();
        }

        private void radiobtn_Efectivo_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarCamposPago();
        }

        private void radiobtn_Transferencia_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarCamposPago();
        }

        private void radiobtn_Mixto_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarCamposPago();
        }

        private void txt_Efectivo_TextChanged(object sender, EventArgs e)
        {
            CalcularFaltaPagar();
        }

        private void txt_Transferencia_TextChanged(object sender, EventArgs e)
        {
            CalcularFaltaPagar();
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void CalcularFaltaPagar()
        {
            decimal efectivo = 0, transferencia = 0;

            decimal.TryParse(txt_Efectivo.Text, out efectivo);
            decimal.TryParse(txt_Transferencia.Text, out transferencia);

            decimal pagado = efectivo + transferencia;

            decimal total = 0;

            // Obtener el total desde el label
            string textoTotal = lbl_TotalVenta.Text.Replace("$", "").Trim();
            decimal.TryParse(textoTotal, out total);


            decimal falta = total - pagado;
            if (falta < 0) falta = 0;

            lbl_FaltaPagar.Text = $"${falta:N2}";
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ActualizarTotalGeneral()
        {
            decimal total = carrito.Sum(item => item.Total);
            lbl_TotalVenta.Text = $"${total:N2}";
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ActualizarStockDisponible()
        {
            string producto = cbo_ProductosRegistro.SelectedItem?.ToString();
            string tamaño = cbo_TamañoRegistro.SelectedItem?.ToString();
            string estilo = cbo_EstiloRegistro.SelectedItem?.ToString();
            string color = cbo_ColorRegistro.SelectedItem?.ToString();
            string tela = cbo_TelaRegistro.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(producto) || string.IsNullOrEmpty(tamaño) ||
                string.IsNullOrEmpty(estilo) || string.IsNullOrEmpty(color) || string.IsNullOrEmpty(tela))
            {
                lbl_StockDisponible.Text = "Stock Disponible: -";
                return;
            }

            int stockDB = 0;

            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                con.Open();
                string query = @"SELECT Cantidad FROM MenuAdministradorStock 
                         WHERE Producto = @Producto AND Tamaño = @Tamaño 
                         AND Estilo = @Estilo AND Color = @Color AND Tela = @Tela";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Producto", producto);
                    cmd.Parameters.AddWithValue("@Tamaño", tamaño);
                    cmd.Parameters.AddWithValue("@Estilo", estilo);
                    cmd.Parameters.AddWithValue("@Color", color);
                    cmd.Parameters.AddWithValue("@Tela", tela);

                    object result = cmd.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int stock))
                    {
                        stockDB = stock;
                    }
                }
            }

            // Ahora restar cantidades del carrito para productos iguales
            int cantidadEnCarrito = carrito
                .Where(c => c.Producto == producto && c.Tamaño == tamaño && c.Estilo == estilo
                            && c.Color == color && c.Tela == tela)
                .Sum(c => c.Cantidad);

            int stockRestante = stockDB - cantidadEnCarrito;
            if (stockRestante < 0) stockRestante = 0;

            lbl_StockDisponible.Text = $"Stock Disponible: {stockRestante}";
        }

    }
}
