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
using ClosedXML.Excel;
using System.IO; // Agregar esta línea al principio

namespace IndumentariaTextil
{
    public partial class MenuAdministradorReportes : Form
    {
        // Declarar la variable usuarioActual a nivel de clase
        private string usuarioActual;

        public MenuAdministradorReportes(string usuarioActual)
        {
            InitializeComponent();
            this.usuarioActual = usuarioActual; // Asignar el valor pasado al constructor
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void MenuEmpleadoReportes_Load(object sender, EventArgs e)
        {
            CargarRegistro();
            EstilizarDataGridView();
            ConfigurarAnchoColumnas();
            AgregarPunto();
            CargarTotalVentasDelUsuario();
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void CargarRegistro(DateTime? fechaFiltro = null)
        {
            using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
            {
                con.Open();

                // Query para obtener las ventas del día seleccionado o todas si no se selecciona ninguna
                string query = "SELECT * FROM MenuEmpleadoRegistroDeVenta WHERE 1 = 1"; // Agregar condición base

                // Si se pasa una fecha, añadir filtro por fecha
                if (fechaFiltro.HasValue)
                {
                    query += " AND CAST(Fecha AS DATE) = @Fecha"; // Filtro por fecha
                }

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                // Si se pasa una fecha, agregar el parámetro al comando
                if (fechaFiltro.HasValue)
                {
                    da.SelectCommand.Parameters.AddWithValue("@Fecha", fechaFiltro.Value.Date); // Filtra por fecha
                }

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgb_AdministradorReporteDeVenta.DataSource = dt; // Asignar los datos al DataGridView
            }

            if (dgb_AdministradorReporteDeVenta.Columns.Contains("Id"))
            {
                dgb_AdministradorReporteDeVenta.Columns["Id"].Visible = false;
            }
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_GuardarVentas_Click(object sender, EventArgs e)
        {
            if (!R_VentaDelDia.Checked && !R_TodasLasVentas.Checked)
            {
                MessageBox.Show("Por favor, seleccione 'Venta del Día' o 'Todas las Ventas' antes de guardar.",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgb_AdministradorReporteDeVenta.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rutaPlantilla = @"C:\TheyClarity\Proyecto Indumentaria Textil\IndumentariaTextil\archivos\ReporteVenta.xlsx";
            if (!File.Exists(rutaPlantilla))
            {
                MessageBox.Show("La plantilla de Excel no se encuentra.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var workbook = new XLWorkbook(rutaPlantilla))
            {
                var worksheet = workbook.Worksheet("Ventas");

                worksheet.Cell("A3").Value = "Fecha del Reporte: " + DateTime.Now.ToString("dd-MM-yyyy");

                int headerEndRow = 6;
                int footStartRowOriginal = 8;
                int filasDatos = dgb_AdministradorReporteDeVenta.Rows.Count;
                int dataStartRow = headerEndRow + 1;
                int dataEndRow = dataStartRow + filasDatos - 1;
                int rowWhereWeWantFoot = dataEndRow + 2;
                int totalRowsToInsert = rowWhereWeWantFoot - footStartRowOriginal;
                if (totalRowsToInsert < 0) totalRowsToInsert = 0;
                if (totalRowsToInsert > 0)
                {
                    worksheet.Row(footStartRowOriginal).InsertRowsAbove(totalRowsToInsert);
                }
                int nuevaFilaFooter = footStartRowOriginal + totalRowsToInsert;

                for (int i = 0; i < filasDatos; i++)
                {
                    int colExcel = 1;
                    for (int j = 0; j < dgb_AdministradorReporteDeVenta.Columns.Count; j++)
                    {
                        string colName = dgb_AdministradorReporteDeVenta.Columns[j].Name;
                        if (colName == "Fecha" || colName == "Id")
                            continue;

                        var valor = dgb_AdministradorReporteDeVenta.Rows[i].Cells[j].Value?.ToString() ?? "";
                        worksheet.Cell(dataStartRow + i, colExcel).Value = valor;
                        worksheet.Cell(dataStartRow + i, colExcel).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        colExcel++;
                    }
                }

                decimal sumaTotal = dgb_AdministradorReporteDeVenta.Rows
                    .Cast<DataGridViewRow>()
                    .Sum(r => Convert.ToDecimal(r.Cells["Total"].Value));
                int sumaCantidad = dgb_AdministradorReporteDeVenta.Rows
                    .Cast<DataGridViewRow>()
                    .Sum(r => Convert.ToInt32(r.Cells["Cantidad"].Value));

                worksheet.Cell(nuevaFilaFooter, 4).Value = sumaCantidad;
                worksheet.Cell(nuevaFilaFooter, 8).Value = sumaTotal;

                if (filasDatos > 0)
                {
                    int lastDataRow = dataStartRow + filasDatos - 1;
                    int startCol = 1;
                    int endCol = 9;
                    var rangeDatos = worksheet.Range(dataStartRow, startCol, lastDataRow, endCol);
                    rangeDatos.Style.Font.FontSize = 14;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    FileName = "Reporte de Venta " + DateTime.Now.ToString("dd-MM-yyyy") + ".xlsx"
                };

                //////////////////////////////////////////////////////////////////////////////////////////////////////////////

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    workbook.SaveAs(saveFileDialog.FileName);
                    MessageBox.Show("Reporte de Venta generada con éxito.",
                                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Confirmar eliminación después de guardar
                    var confirmResult = MessageBox.Show("¿Desea eliminar las ventas mostradas en pantalla?",
                                                        "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirmResult == DialogResult.Yes)
                    {
                        using (SqlConnection con = new SqlConnection("server=localhost; database=Indumentaria_Textil; integrated security=true"))
                        {
                            con.Open();
                            string deleteQuery = "";

                            if (R_VentaDelDia.Checked)
                            {
                                DateTime fechaSeleccionada = dateTimePickerFecha.Value.Date;
                                deleteQuery = "DELETE FROM MenuEmpleadoRegistroDeVenta WHERE CAST(Fecha AS DATE) = @Fecha";
                                using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
                                {
                                    cmd.Parameters.AddWithValue("@Fecha", fechaSeleccionada);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else if (R_TodasLasVentas.Checked)
                            {
                                deleteQuery = "DELETE FROM MenuEmpleadoRegistroDeVenta";
                                using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
                                {
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        // Refrescar DataGridView y Total
                        CargarRegistro();
                        CargarTotalVentasDelUsuario();
                        MessageBox.Show("Ventas eliminadas exitosamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_BuscarVenta_Click(object sender, EventArgs e)
        {
            if (R_TodasLasVentas.Checked)
            {
                // Cargar todas las ventas
                CargarRegistro(null);
            }
            else
            {
                // Cargar solo la fecha seleccionada
                DateTime fechaSeleccionada = dateTimePickerFecha.Value.Date;
                CargarRegistro(fechaSeleccionada);
            }

            CargarTotalVentasDelUsuario();
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void EstilizarDataGridView()
        {
            // Quitar bordes externos
            dgb_AdministradorReporteDeVenta.BorderStyle = BorderStyle.None;

            // Color uniforme para todas las filas
            dgb_AdministradorReporteDeVenta.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(001, 74, 112);
            dgb_AdministradorReporteDeVenta.DefaultCellStyle.ForeColor = System.Drawing.Color.White; // Color del texto

            // Bordes de celdas
            dgb_AdministradorReporteDeVenta.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Color de fondo y texto para la selección
            dgb_AdministradorReporteDeVenta.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(001, 50, 77);
            dgb_AdministradorReporteDeVenta.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            // Color de fondo general
            dgb_AdministradorReporteDeVenta.BackgroundColor = System.Drawing.Color.White;

            // Deshabilitar estilos visuales predeterminados
            dgb_AdministradorReporteDeVenta.EnableHeadersVisualStyles = false;

            // Estilo del encabezado
            dgb_AdministradorReporteDeVenta.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgb_AdministradorReporteDeVenta.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(20, 25, 72);
            dgb_AdministradorReporteDeVenta.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgb_AdministradorReporteDeVenta.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Montserrat", 12, FontStyle.Bold);


            // Ajuste de altura de filas y encabezados
            dgb_AdministradorReporteDeVenta.RowTemplate.Height = 40;
            dgb_AdministradorReporteDeVenta.ColumnHeadersHeight = 50;

            // Ajuste de tamaño de las columnas
            dgb_AdministradorReporteDeVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Deshabilitar la posibilidad de agregar nuevas filas desde la interfaz
            dgb_AdministradorReporteDeVenta.AllowUserToAddRows = false;

            // Deshabilitar el modo de selección múltiple
            dgb_AdministradorReporteDeVenta.MultiSelect = false;

            // Ajustar el modo de selección
            dgb_AdministradorReporteDeVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void ConfigurarAnchoColumnas()
        {
            //// Establecer el modo de ajuste automático a 'Fill' para que todas las columnas se adapten proporcionalmente
            //dgb_AdministradorStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar las columnas que no tienen imágenes o botones con tamaños proporcionales
            dgb_AdministradorReporteDeVenta.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorReporteDeVenta.Columns["Usuario"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorReporteDeVenta.Columns["Producto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorReporteDeVenta.Columns["Tamaño"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorReporteDeVenta.Columns["Estilo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorReporteDeVenta.Columns["Tela"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorReporteDeVenta.Columns["Color"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorReporteDeVenta.Columns["Cantidad"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorReporteDeVenta.Columns["Pago"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorReporteDeVenta.Columns["Fecha"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgb_AdministradorReporteDeVenta.Columns["Total"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Configurar las columnas en el orden deseado
            dgb_AdministradorReporteDeVenta.Columns["Id"].DisplayIndex = 0;
            dgb_AdministradorReporteDeVenta.Columns["Usuario"].DisplayIndex = 1;
            dgb_AdministradorReporteDeVenta.Columns["Producto"].DisplayIndex = 2;
            dgb_AdministradorReporteDeVenta.Columns["Tamaño"].DisplayIndex = 3;
            dgb_AdministradorReporteDeVenta.Columns["Estilo"].DisplayIndex = 4;
            dgb_AdministradorReporteDeVenta.Columns["Tela"].DisplayIndex = 5;
            dgb_AdministradorReporteDeVenta.Columns["Color"].DisplayIndex = 6;
            dgb_AdministradorReporteDeVenta.Columns["Cantidad"].DisplayIndex = 7;
            dgb_AdministradorReporteDeVenta.Columns["Pago"].DisplayIndex = 8;
            dgb_AdministradorReporteDeVenta.Columns["Fecha"].DisplayIndex = 9;
            dgb_AdministradorReporteDeVenta.Columns["Total"].DisplayIndex = 10;
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void AgregarPunto()
        {
            // Asumiendo que tu DataGridView se llama dgb_EmpleadoRegistro
            // y la columna con el valor se llama "Total".
            var colTotal = dgb_AdministradorReporteDeVenta.Columns["Total"];

            // Formato "N0" mostrará separador de miles con la configuración regional del sistema.
            // Por ejemplo, si tu Windows usa "." como separador, verás "20.000".
            // Si tu Windows usa "," verás "20,000".
            colTotal.DefaultCellStyle.Format = "N0";
        }

        //////////////////////////////////////////////////////////////////////////////////////////////

        private void CargarTotalVentasDelUsuario()
        {
            decimal totalVentas = 0;

            // Recorremos las filas del DataGridView (ya filtradas por usuario)
            foreach (DataGridViewRow row in dgb_AdministradorReporteDeVenta.Rows)
            {
                if (row.Cells["Total"].Value != null && decimal.TryParse(row.Cells["Total"].Value.ToString(), out decimal valor))
                {
                    totalVentas += valor;
                }
            }

            // Mostrar en el Label
            lbl_TotalVenta.Text = $"Total: {totalVentas:N2}";
        }
    }
}
