using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InterfazCotizacion;
using InterfazProductos;
using InterfazVenta;
using MotoAccess.clases;
using MotoAccess.entidades;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Drawing.Imaging;
using System.Globalization;

namespace MotoAccess
{
    public partial class frmReportes : Form
    {

        // Managers para acceder a los datos
        private clsProductos productosManager;
        private clsVentas ventasManager;
        // Importar la API de Windows para modificar los botones
        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        [DllImport("user32.dll")]
        private static extern bool RemoveMenu(IntPtr hMenu, uint uPosition, uint uFlags);

        private const uint MF_BYCOMMAND = 0x00000000;
        private const uint SC_CLOSE = 0xF060;

        public frmReportes()
        {
            InitializeComponent();
            // Desactivar la X (cerrar)
            IntPtr hMenu = GetSystemMenu(this.Handle, false);
            RemoveMenu(hMenu, SC_CLOSE, MF_BYCOMMAND);  // Esto desactiva la X
            mostrarPorRoles();
            InicializarManagers();
            ConfigurarControlesIniciales();
        }

        private void InicializarManagers()
        {
            productosManager = new clsProductos();
            ventasManager = new clsVentas();
        }
        private void mostrarPorRoles()
        {
            switch (Sesion.usuarioActual.rol)
            {
                case "Gerente":
                    break;
                case "Almacenista":
                    this.lblMenuReportes.Visible = false;
                    this.lblMenuVentas.Visible = false;
                    this.lblMenuCotizaciones.Visible = false;
                    this.lblMenuUsuarios.Visible = false;
                    this.lblMenuProductos.Location = new Point(96, 8);
                    this.lblMenuCategorias.Location = new Point(207, 9);
                    break;
                case "Encargado de caja":
                    this.lblMenuProductos.Visible = false;
                    this.lblMenuCategorias.Visible = false;
                    this.lblMenuUsuarios.Visible = false;
                    this.lblMenuReportes.Visible = false;
                    break;
            }
        }

        private void ConfigurarControlesIniciales()
        {
            // Configurar estado inicial
            rbtnProductos.Checked = true;
            MostrarControlesProductos();

            // Configurar fechas por defecto
            dtpFechaInicial.Value = DateTime.Now.AddDays(-30);
            dtpFechaFinal.Value = DateTime.Now;
        }

        private void MostrarControlesProductos()
        {
            // Ocultar grupos de fecha
            gbxFechaInicial.Visible = false;
            gbxFechaFinal.Visible = false;

            // Configurar DataGridView para productos
            ConfigurarDataGridViewProductos();

            // Cargar datos de productos
            CargarDatosProductos();
        }

        private void MostrarControlesVentas()
        {
            // Mostrar grupos de fecha
            gbxFechaInicial.Visible = true;
            gbxFechaFinal.Visible = true;

            // Configurar DataGridView para ventas
            ConfigurarDataGridViewVentas();

            // Cargar datos de ventas según fechas seleccionadas
            CargarDatosVentas();
        }

        private void ConfigurarDataGridViewProductos()
        {
            // Limpiar columnas existentes
            tblProductos.Columns.Clear();

            // Agregar columnas para productos
            tblProductos.Columns.Add("IDProducto", "ID Producto");
            tblProductos.Columns.Add("Nombre", "Nombre");
            tblProductos.Columns.Add("Categoria", "Categoría");
            tblProductos.Columns.Add("Stock", "Stock");
            tblProductos.Columns.Add("Precio", "Precio");
            tblProductos.Columns.Add("FechaRegistro", "Fecha Registro");

            // Configurar autoajuste de columnas
            tblProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar formato para columnas numéricas
            if (tblProductos.Columns["Precio"] != null)
            {
                tblProductos.Columns["Precio"].DefaultCellStyle.Format = "C2";
                tblProductos.Columns["Precio"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (tblProductos.Columns["Stock"] != null)
            {
                tblProductos.Columns["Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void ConfigurarDataGridViewVentas()
        {
            // Limpiar columnas existentes
            tblProductos.Columns.Clear();

            // Agregar columnas para ventas
            tblProductos.Columns.Add("IDVenta", "ID Venta");
            tblProductos.Columns.Add("Fecha", "Fecha");
            tblProductos.Columns.Add("Total", "Total");
            tblProductos.Columns.Add("IDCotizacion", "ID Cotización");

            // Configurar autoajuste de columnas
            tblProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar formato para columnas
            if (tblProductos.Columns["Total"] != null)
            {
                tblProductos.Columns["Total"].DefaultCellStyle.Format = "C2";
                tblProductos.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (tblProductos.Columns["Fecha"] != null)
            {
                tblProductos.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy";
                tblProductos.Columns["Fecha"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void CargarDatosProductos()
        {
            try
            {
                // Limpiar datos existentes
                tblProductos.Rows.Clear();

                // Obtener productos
                List<Productos> productos = productosManager.buscar();

                if (productos != null && productos.Count > 0)
                {
                    foreach (var producto in productos)
                    {
                        // Agregar fila al DataGridView
                        tblProductos.Rows.Add(
                            producto.IDProducto,
                            producto.Nombre,
                            producto.categoria?.Nombre ?? "Sin categoría",
                            producto.Stock,
                            producto.Precio.ToString("C2", new CultureInfo("es-MX")),
                            producto.FechaRegistro.ToString("dd/MM/yyyy")
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatosVentas()
        {
            try
            {
                // Limpiar datos existentes
                tblProductos.Rows.Clear();

                DateTime fechaInicio = dtpFechaInicial.Value.Date;
                DateTime fechaFin = dtpFechaFinal.Value.Date.AddDays(1).AddSeconds(-1);

                // Validar que la fecha final no sea menor que la inicial
                if (fechaFin < fechaInicio)
                {
                    MessageBox.Show("La fecha final no puede ser menor que la fecha inicial",
                                  "Error de fecha", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtener ventas filtradas por fecha
                List<Ventas> ventas = ventasManager.Buscar()
                    .Where(v => v.Fecha >= fechaInicio && v.Fecha <= fechaFin)
                    .ToList();

                if (ventas != null && ventas.Count > 0)
                {
                    foreach (var venta in ventas)
                    {
                        // Agregar fila al DataGridView
                        tblProductos.Rows.Add(
                            venta.IDVenta,
                            venta.Fecha.ToString("dd/MM/yyyy"),
                            venta.Total.ToString("C2", new CultureInfo("es-MX")),
                            venta.IDCotizacion?.ToString() ?? "N/A"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ventas: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void mouseEnterMenu(Label label)
        {
            label.BackColor = Color.FromArgb(64, 64, 64);
            label.ForeColor = Color.White;
            Cursor = Cursors.Hand;
        }
        private void mouseLeaveMenu(Label label)
        {
            label.BackColor = Color.FromArgb(250, 49, 49);
            label.ForeColor = Color.Black;
            Cursor = Cursors.Default;
        }
        private void lblMenuInicio_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(lblMenuInicio);
        }

        private void lblMenuInicio_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(lblMenuInicio);
        }

        private void lblMenuVentas_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(lblMenuVentas);
        }

        private void lblMenuVentas_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(lblMenuVentas);
        }

        private void lblMenuCotizaciones_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(lblMenuCotizaciones);
        }

        private void lblMenuCotizaciones_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(lblMenuCotizaciones);
        }

        private void lblMenuProductos_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(lblMenuProductos);
        }

        private void lblMenuProductos_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(lblMenuProductos);
        }

        private void lblMenuCategorias_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(lblMenuCategorias);
        }

        private void lblMenuCategorias_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(lblMenuCategorias);
        }

        private void lblMenuUsuarios_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(lblMenuUsuarios);
        }

        private void lblMenuUsuarios_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(lblMenuUsuarios);
        }

        private void lblMenuInicio_Click(object sender, EventArgs e)
        {
            frmMenuPrincipal menu = new frmMenuPrincipal();
            menu.Show();
            this.Close();
        }

        private void lblMenuVentas_Click(object sender, EventArgs e)
        {
            frmVentas ventas = new frmVentas();
            this.Close();
            ventas.Show();
        }

        private void lblMenuCotizaciones_Click(object sender, EventArgs e)
        {
            frmCotizaciones cotizaciones = new frmCotizaciones();
            this.Close();
            cotizaciones.Show();
        }

        private void lblMenuProductos_Click(object sender, EventArgs e)
        {
            frmProductos productos = new frmProductos();
            this.Close();
            productos.Show();
        }

        private void lblMenuCategorias_Click(object sender, EventArgs e)
        {
            frmCategorias categorias = new frmCategorias();
            this.Close();
            categorias.Show();
        }

        private void lblMenuUsuarios_Click(object sender, EventArgs e)
        {
            frmUsuarios usuarios = new frmUsuarios();
            this.Close();
            usuarios.Show();
        }

        private void Reportes_Load(object sender, EventArgs e)
        {
            try
            {
                var ubicacion = Utilidades.ObtenerUbicacion();
                lblMenuUbicacion.Text = $"Ubicación: {ubicacion.city}, {ubicacion.regionName}";
            }
            catch
            {
                lblMenuUbicacion.Text = "Ubicación no disponible";
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblMenuFecha.Text = $"Fecha: {Utilidades.ObtenerFechaActual()}";
            lblMenuHora.Text = $"Hora: {Utilidades.ObtenerHoraActual()}";
        }
        private void frmReportes_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // Finalmente, llamar a Application.Exit() para asegurarnos de que la aplicación se cierre
                Console.WriteLine("Cerrado por x desde reportes");
                Application.Exit();
            }
            else
            {
                e.Cancel = true;  // Cancela el cierre si no fue por la "X" (es decir, por código)
            }
        }

        private void lblMenuReportes_Click(object sender, EventArgs e)
        {

        }

        private void gbxFechaFinal_Enter(object sender, EventArgs e)
        {

        }

        private void rbtnProductos_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnProductos.Checked)
            {
                MostrarControlesProductos();
            }
        }

        private void rbtnVentas_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnVentas.Checked)
            {
                MostrarControlesVentas();
            }
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                // Primero cargar los datos según el tipo de reporte
                if (rbtnVentas.Checked)
                {
                    CargarDatosVentas();
                }
                else if (rbtnProductos.Checked)
                {
                    CargarDatosProductos();
                }

                // Verificar si hay datos
                if (tblProductos.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos para generar el reporte", "Información",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Generar PDF
                GenerarPDF();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerarPDF()
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF Files|*.pdf";
            saveFileDialog.Title = "Guardar Reporte";

            string reportType = rbtnProductos.Checked ? "Productos" : "Ventas";
            saveFileDialog.FileName = $"Reporte_{reportType}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                Document document = new Document(PageSize.A4.Rotate());

                try
                {
                    PdfWriter.GetInstance(document, new FileStream(saveFileDialog.FileName, FileMode.Create));
                    document.Open();

                    // Título del reporte
                    iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                    string titulo = rbtnProductos.Checked ? "REPORTE DE PRODUCTOS" : "REPORTE DE VENTAS";
                    Paragraph title = new Paragraph(titulo, titleFont);
                    title.Alignment = Element.ALIGN_CENTER;
                    title.SpacingAfter = 10f;
                    document.Add(title);

                    // Información de fechas si es reporte de ventas
                    if (rbtnVentas.Checked)
                    {
                        iTextSharp.text.Font infoFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
                        string fechaInfo = $"Período: {dtpFechaInicial.Value:dd/MM/yyyy} - {dtpFechaFinal.Value:dd/MM/yyyy}";
                        Paragraph fechaParagraph = new Paragraph(fechaInfo, infoFont);
                        fechaParagraph.SpacingAfter = 5f;
                        document.Add(fechaParagraph);
                    }

                    // Fecha de generación
                    iTextSharp.text.Font dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
                    Paragraph date = new Paragraph($"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm:ss}", dateFont);
                    date.Alignment = Element.ALIGN_RIGHT;
                    date.SpacingAfter = 10f;
                    document.Add(date);

                    // Crear tabla PDF
                    PdfPTable pdfTable = new PdfPTable(tblProductos.Columns.Count);
                    pdfTable.WidthPercentage = 100;

                    // Encabezados de columnas
                    iTextSharp.text.Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                    foreach (DataGridViewColumn column in tblProductos.Columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, headerFont));
                        cell.BackgroundColor = new BaseColor(220, 220, 220);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Padding = 5;
                        pdfTable.AddCell(cell);
                    }

                    // Datos de la tabla
                    iTextSharp.text.Font cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
                    foreach (DataGridViewRow row in tblProductos.Rows)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (cell.Value != null)
                            {
                                string cellValue = cell.Value.ToString();

                                // Formatear valores numéricos
                                if (tblProductos.Columns[cell.ColumnIndex].HeaderText == "Precio" ||
                                    tblProductos.Columns[cell.ColumnIndex].HeaderText == "Total")
                                {
                                    if (decimal.TryParse(cellValue, NumberStyles.Currency, new CultureInfo("es-MX"), out decimal valor))
                                    {
                                        cellValue = valor.ToString("C2", new CultureInfo("es-MX"));
                                    }
                                }

                                PdfPCell pdfCell = new PdfPCell(new Phrase(cellValue, cellFont));
                                pdfCell.Padding = 4;

                                // Alinear a la derecha para números
                                if (tblProductos.Columns[cell.ColumnIndex].HeaderText == "Stock" ||
                                    tblProductos.Columns[cell.ColumnIndex].HeaderText == "Precio" ||
                                    tblProductos.Columns[cell.ColumnIndex].HeaderText == "Total")
                                {
                                    pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                                }
                                else
                                {
                                    pdfCell.HorizontalAlignment = Element.ALIGN_LEFT;
                                }

                                pdfTable.AddCell(pdfCell);
                            }
                            else
                            {
                                PdfPCell pdfCell = new PdfPCell(new Phrase("", cellFont));
                                pdfCell.Padding = 4;
                                pdfTable.AddCell(pdfCell);
                            }
                        }
                    }

                    document.Add(pdfTable);

                    // Total de registros
                    Paragraph total = new Paragraph($"Total de registros: {tblProductos.Rows.Count}", dateFont);
                    total.Alignment = Element.ALIGN_RIGHT;
                    total.SpacingBefore = 10f;
                    document.Add(total);

                    MessageBox.Show($"Reporte guardado exitosamente:\n{saveFileDialog.FileName}",
                                  "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al generar PDF: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    document.Close();
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            try
            {
                // Limpiar el DataGridView
                tblProductos.Rows.Clear();

                // Restablecer fechas por defecto
                dtpFechaInicial.Value = DateTime.Now.AddDays(-30);
                dtpFechaFinal.Value = DateTime.Now;

                // Si está en modo productos, recargar los productos
                if (rbtnProductos.Checked)
                {
                    CargarDatosProductos();
                }

                MessageBox.Show("Formulario limpiado correctamente", "Éxito",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al limpiar: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void dtpFechaInicial_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
