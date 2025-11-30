using InterfazProductos;
using InterfazVenta;
using MotoAccess;
using MotoAccess.clases;
using MotoAccess.entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace InterfazCotizacion
{
    public partial class frmCotizaciones : Form
    {
        // Variables para manejar los datos
        private List<DetallesCotizacion> detallesCotizacion = new List<DetallesCotizacion>();
        private Cotizaciones cotizacionActual = null;
        private clsCotizaciones managerCotizaciones = new clsCotizaciones();
        private clsProductos managerProductos = new clsProductos();
        private TextBoxEvent textBoxEvent;

        // DataTable para mostrar detalles en el DataGridView
        private System.Data.DataTable tablaDetalles = new System.Data.DataTable();

        // Importar la API de Windows para modificar los botones
        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        [DllImport("user32.dll")]
        private static extern bool RemoveMenu(IntPtr hMenu, uint uPosition, uint uFlags);

        private const uint MF_BYCOMMAND = 0x00000000;
        private const uint SC_CLOSE = 0xF060;

        public frmCotizaciones()
        {
            InitializeComponent();

            // Desactivar la X (cerrar)
            IntPtr hMenu = GetSystemMenu(this.Handle, false);
            RemoveMenu(hMenu, SC_CLOSE, MF_BYCOMMAND);
            mostrarPorRoles();
            InicializarDataTable();
            textBoxEvent = new TextBoxEvent();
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


        private void InicializarDataTable()
        {
            tablaDetalles = new System.Data.DataTable();
            // Crear columnas para detalles
            tablaDetalles.Columns.Add("IDProducto", typeof(int));
            tablaDetalles.Columns.Add("Producto", typeof(string));
            tablaDetalles.Columns.Add("Precio", typeof(decimal));
            tablaDetalles.Columns.Add("Cantidad", typeof(int));
            tablaDetalles.Columns.Add("Subtotal", typeof(decimal));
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
        private void Cotizaciones_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // Finalmente, llamar a Application.Exit() para asegurarnos de que la aplicación se cierre
                Console.WriteLine("Cerrado por x desde cotizaciones");
                Application.Exit();
            }
            else
            {
                e.Cancel = true;  // Cancela el cierre si no fue por la "X" (es decir, por código)
            }
        }

        private void CargarDetalles()
        {

            // Configurar DataGridView para mostrar detalles
            tblCotizaciones.DataSource = null; // IMPORTANTE: Liberar primero
            tblCotizaciones.Columns.Clear();

            // Si el DataTable no está inicializado, inicializarlo
            if (tablaDetalles == null)
            {
                InicializarDataTable();
            }
            else
            {
                tablaDetalles.Clear();
            }

            // Llenar el DataTable con los detalles actuales
            CargarDetallesEnDataGridView();

            // Asignar el DataSource
            tblCotizaciones.DataSource = tablaDetalles;
        }

        // NUEVO MÉTODO PARA LLENAR EL DATATABLE
        private void CargarDetallesEnDataGridView()
        {
            tablaDetalles.Rows.Clear();

            foreach (var detalle in detallesCotizacion)
            {
                var producto = managerProductos.buscar(detalle.IDProducto);
                if (producto != null)
                {
                    decimal subtotal = producto.Precio * detalle.Cantidad;
                    tablaDetalles.Rows.Add(
                        detalle.IDProducto,
                        producto.Nombre,
                        producto.Precio,
                        detalle.Cantidad,
                        subtotal
                    );
                }
            }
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

        private void lblMenuReportes_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(lblMenuReportes);
        }

        private void lblMenuReportes_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(lblMenuReportes);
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

        private void lblMenuReportes_Click(object sender, EventArgs e)
        {
            frmReportes reportes = new frmReportes();
            this.Close();
            reportes.Show();
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            lblMenuFecha.Text = $"Fecha: {Utilidades.ObtenerFechaActual()}";
            lblMenuHora.Text = $"Hora: {Utilidades.ObtenerHoraActual()}";
        }

        private void frmCotizaciones_Load(object sender, EventArgs e)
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

            // Mostrar cotizaciones al cargar el formulario
            CargarCotizaciones();
        }

        private void btnBuscarCotizacion_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBuscarCotizacion.Text))
            {
                MessageBox.Show("Ingrese un ID de cotización", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtBuscarCotizacion.Text, out int idCotizacion))
            {
                MessageBox.Show("ID de cotización inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            cotizacionActual = managerCotizaciones.Buscar(idCotizacion);

            if (cotizacionActual != null)
            {
                // Cargar detalles de la cotización
                detallesCotizacion = managerCotizaciones.ObtenerDetalles(idCotizacion);
                CargarDetalles();
                btnRegistrar.Text = "Modificar";
                btnRegistrar.BackColor = Color.Orange;
                CalcularTotales();
            }
            else
            {
                MessageBox.Show("Cotización inexistente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void lblMenuCotizaciones_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIDProducto.Text))
            {
                MessageBox.Show("Ingrese un ID de producto", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtIDProducto.Text, out int idProducto))
            {
                MessageBox.Show("ID de producto inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var producto = managerProductos.buscar(idProducto);

            if (producto != null)
            {
                txtProducto.Text = producto.Nombre;
                txtPrecio.Text = producto.Precio.ToString("C2", new CultureInfo("es-MX")); // Cambio aquí
                txtStock.Text = producto.Stock.ToString();
                nudCantidad.Maximum = producto.Stock;
                nudCantidad.Minimum = 1;
            }
            else
            {
                MessageBox.Show("Producto inexistente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LimpiarCamposProducto();
            }
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtIDProducto.Text) || string.IsNullOrEmpty(txtProducto.Text))
            {
                MessageBox.Show("Busque un producto", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtIDProducto.Text, out int idProducto))
            {
                MessageBox.Show("ID de producto inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ALTERNATIVA MÁS SEGURA - Obtener el precio directamente del producto
            var producto = managerProductos.buscar(idProducto);
            if (producto == null)
            {
                MessageBox.Show("Producto inexistente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal precio = producto.Precio; // Usar el precio directamente de la base de datos
            int cantidad = (int)nudCantidad.Value;

            // Verificar si el producto ya está en la lista
            var detalleExistente = detallesCotizacion.FirstOrDefault(d => d.IDProducto == idProducto);

            if (detalleExistente != null)
            {
                detalleExistente.Cantidad += cantidad;
            }
            else
            {
                detallesCotizacion.Add(new DetallesCotizacion
                {
                    IDProducto = idProducto,
                    Cantidad = cantidad
                });
            }

            // Cambiar a vista de detalles y cargar los datos
            CargarDetalles();
            CalcularTotales();
            LimpiarCamposProducto();
        }

        private void btnEliminarProducto_Click(object sender, EventArgs e)
        {
            if (tblCotizaciones.CurrentRow != null && tblCotizaciones.DataSource == tablaDetalles)
            {
                // Verificar que la fila seleccionada tenga datos
                if (tblCotizaciones.CurrentRow.Cells["IDProducto"].Value != null)
                {
                    int idProducto = Convert.ToInt32(tblCotizaciones.CurrentRow.Cells["IDProducto"].Value);
                    detallesCotizacion.RemoveAll(d => d.IDProducto == idProducto);
                    CargarDetallesEnDataGridView();
                    CalcularTotales();
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto de la lista para eliminar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (detallesCotizacion.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // FORMA CORRECTA DE CONVERTIR EL TOTAL con cultura MXN
            decimal total;
            if (!decimal.TryParse(txtTotal.Text, NumberStyles.Currency, new CultureInfo("es-MX"), out total))
            {
                MessageBox.Show("Formato de total inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cotizacionActual == null)
            {
                // NUEVA COTIZACIÓN
                var nuevaCotizacion = new Cotizaciones
                {
                    Total = total,
                    Fecha = DateTime.Now,
                    Estado = "Pendiente"
                };

                if (managerCotizaciones.Registrar(nuevaCotizacion, detallesCotizacion))
                {
                    MessageBox.Show("Cotización realizada exitosamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    CargarCotizaciones();
                }
                else
                {
                    MessageBox.Show("Error al registrar la cotización", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // MODIFICAR COTIZACIÓN EXISTENTE - CON VALIDACIÓN DE CAMBIOS
                var detallesOriginales = managerCotizaciones.ObtenerDetalles(cotizacionActual.IDCotizacion);

                // Verificar si hay cambios
                bool hayCambios = false;

                // Verificar cambio en total
                if (cotizacionActual.Total != total)
                {
                    hayCambios = true;
                }
                else
                {
                    // Verificar cambios en detalles (solo si el total es igual)
                    if (detallesCotizacion.Count != detallesOriginales.Count)
                    {
                        hayCambios = true;
                    }
                    else
                    {
                        // Comparar cada detalle
                        for (int i = 0; i < detallesCotizacion.Count; i++)
                        {
                            var detalleNuevo = detallesCotizacion[i];
                            var detalleOriginal = detallesOriginales[i];

                            if (detalleNuevo.IDProducto != detalleOriginal.IDProducto ||
                                detalleNuevo.Cantidad != detalleOriginal.Cantidad)
                            {
                                hayCambios = true;
                                break;
                            }
                        }
                    }
                }

                if (!hayCambios)
                {
                    LimpiarFormulario();
                    return;
                }

                // Confirmar antes de modificar
                DialogResult confirm = MessageBox.Show(
                    "¿Desea modificar esta cotización?",
                    "Confirmar modificación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm != DialogResult.Yes)
                {
                    LimpiarFormulario();
                    return;
                }

                cotizacionActual.Total = total;

                if (managerCotizaciones.Modificar(cotizacionActual, detallesCotizacion))
                {
                    MessageBox.Show("Cotización modificada exitosamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    CargarCotizaciones();
                }
                else
                {
                    MessageBox.Show("Error al modificar la cotización", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void chkDescuento_CheckedChanged(object sender, EventArgs e)
        {
            CalcularTotales();
        }

        private void nudCantidad_ValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtIDProducto.Text) && int.TryParse(txtIDProducto.Text, out int idProducto))
            {
                var producto = managerProductos.buscar(idProducto);
                if (producto != null)
                {
                    int cantidad = (int)nudCantidad.Value;
                    txtSubtotal.Text = (producto.Precio * cantidad).ToString("C2", new CultureInfo("es-MX")); // Cambio aquí
                }
            }
        }

        private void txtBuscarCotizacion_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.numberKeyPress(e);
        }

        private void txtIDProducto_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.numberKeyPress(e);
        }

        private void txtPagaCon_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPagaCon_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.numberKeyPress(e);
        }

        // ========== MÉTODOS AUXILIARES ==========

        private void CargarCotizaciones()
        {

            // FORZAR recarga completa
            tblCotizaciones.DataSource = null;
            tblCotizaciones.Rows.Clear();
            tblCotizaciones.Refresh();

            // Agregar columnas
            tblCotizaciones.Columns.Clear();
            tblCotizaciones.Columns.Add("IDCotizacion", "ID Cotización");
            tblCotizaciones.Columns.Add("Fecha", "Fecha");
            tblCotizaciones.Columns.Add("Total", "Total");
            tblCotizaciones.Columns.Add("Estado", "Estado");

            // Cargar datos NUEVOS desde la base de datos
            var cotizaciones = managerCotizaciones.Buscar();

            foreach (var cotizacion in cotizaciones)
            {
                tblCotizaciones.Rows.Add(
                    cotizacion.IDCotizacion,
                    cotizacion.Fecha.ToString("dd/MM/yyyy"),
                    cotizacion.Total.ToString("C2", new CultureInfo("es-MX")),
                    cotizacion.Estado
                );
            }

            // Forzar actualización visual
            tblCotizaciones.Refresh();
        }

        private void CalcularTotales()
        {
            decimal subtotal = 0;

            foreach (DataRow row in tablaDetalles.Rows)
            {
                subtotal += Convert.ToDecimal(row["Subtotal"]);
            }

            txtSubtotal.Text = subtotal.ToString("C2", new CultureInfo("es-MX"));
            // Cambio aquí

            decimal descuento = 0;
            if (chkDescuento.Checked)
            {
                descuento = subtotal * 0.10m;
            }

            txtDescuento.Text = descuento.ToString("C2", new CultureInfo("es-MX")); // Cambio aquí

            decimal total = subtotal - descuento;
            txtTotal.Text = total.ToString("C2", new CultureInfo("es-MX")); // Cambio aquí

        }

     

        private void LimpiarFormulario()
        {
            cotizacionActual = null;
            detallesCotizacion.Clear();
            txtBuscarCotizacion.Clear();
            LimpiarCamposProducto();

            // Limpiar el DataTable de forma segura
            if (tablaDetalles != null)
            {
                tablaDetalles.Clear();
            }

            txtSubtotal.Text = 0.ToString("C2", new CultureInfo("es-MX"));
            txtDescuento.Text = 0.ToString("C2", new CultureInfo("es-MX"));
            txtTotal.Text = 0.ToString("C2", new CultureInfo("es-MX"));
            txtPagaCon.Text = 0.ToString("C2", new CultureInfo("es-MX"));
            txtCambio.Text = 0.ToString("C2", new CultureInfo("es-MX"));
            chkDescuento.Checked = false;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.BackColor = Color.Green;

            // Volver a vista de cotizaciones
            CargarCotizaciones(); // Esto ahora funcionará correctamente
        }

        private void LimpiarCamposProducto()
        {
            txtIDProducto.Clear();
            txtProducto.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            nudCantidad.Value = 1;
        }

    }
}
