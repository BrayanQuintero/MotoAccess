using InterfazCotizacion;
using InterfazProductos;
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

namespace InterfazVenta
{
    public partial class frmVentas : Form
    {
        // Variables para manejar los datos
        private List<DetallesVentas> detallesVenta = new List<DetallesVentas>();
        private Ventas ventaActual = null;
        private Cotizaciones cotizacionSeleccionada = null;
        private clsVentas managerVentas = new clsVentas();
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

        public frmVentas()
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

        private void Ventas_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // Finalmente, llamar a Application.Exit() para asegurarnos de que la aplicación se cierre
                Console.WriteLine("Cerrado por x desde ventas");
                Application.Exit();
            }
            else
            {
                e.Cancel = true;  // Cancela el cierre si no fue por la "X" (es decir, por código)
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

        private void CargarDetalles()
        {
            // Configurar DataGridView para mostrar detalles
            tblVentas.DataSource = null;
            tblVentas.Columns.Clear();

            if (tablaDetalles == null)
            {
                InicializarDataTable();
            }
            else
            {
                tablaDetalles.Clear();
            }

            CargarDetallesEnDataGridView();
            tblVentas.DataSource = tablaDetalles;
        }

        private void CargarDetallesEnDataGridView()
        {
            tablaDetalles.Rows.Clear();

            foreach (var detalle in detallesVenta)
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


        private void lblMenuInicio_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(lblMenuInicio);
        }

        private void lblMenuInicio_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(lblMenuInicio);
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

        private void lblMenuReportes_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(lblMenuReportes);
        }

        private void lblMenuReportes_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(lblMenuReportes);
        }

        private void lblMenuInicio_Click(object sender, EventArgs e)
        {
            frmMenuPrincipal menu = new frmMenuPrincipal();
            menu.Show();
            this.Close();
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

        private void lblMenuReportes_Click(object sender, EventArgs e)
        {
            frmReportes reportes = new frmReportes();
            this.Close();
            reportes.Show();
        }

        private void frmVentas_Load(object sender, EventArgs e)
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

            CargarVentas();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblMenuFecha.Text = $"Fecha: {Utilidades.ObtenerFechaActual()}";
            lblMenuHora.Text = $"Hora: {Utilidades.ObtenerHoraActual()}";
        }

        private void lblMenuVentas_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscarVenta_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIDVenta.Text))
            {
                MessageBox.Show("Ingrese el ID de venta", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtIDVenta.Text, out int idVenta))
            {
                MessageBox.Show("ID de venta inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ventaActual = managerVentas.Buscar(idVenta);

            if (ventaActual != null)
            {
                detallesVenta = managerVentas.ObtenerDetalles(idVenta);
                CargarDetalles();
                btnRegistrar.Text = "Modificar";
                btnRegistrar.BackColor = Color.Orange;
                CalcularTotales();
            }
            else
            {
                MessageBox.Show("Venta inexistente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBuscarCotizacion_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIDCotizacion.Text))
            {
                MessageBox.Show("Ingrese un ID de cotización", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtIDCotizacion.Text, out int idCotizacion))
            {
                MessageBox.Show("ID de cotización inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var ventasExistentes = managerVentas.Buscar()
        .Where(v => v.IDCotizacion == idCotizacion)
        .ToList();

            if (ventasExistentes.Any())
            {
                MessageBox.Show($"Esta cotización ya fue utilizada en la venta ID: {ventasExistentes.First().IDVenta}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtIDCotizacion.Clear();
                return;
            }
            cotizacionSeleccionada = managerCotizaciones.Buscar(idCotizacion);

            if (cotizacionSeleccionada != null)
            {
                // Cargar detalles de la cotización
                var detallesCotizacion = managerCotizaciones.ObtenerDetalles(idCotizacion);
                detallesVenta.Clear();

                foreach (var detalleCot in detallesCotizacion)
                {
                    detallesVenta.Add(new DetallesVentas
                    {
                        IDProducto = detalleCot.IDProducto,
                        Cantidad = detalleCot.Cantidad
                    });
                }

                CargarDetalles();
                CalcularTotales();
                this.btnAgregar.Enabled = false;
                this.btnEliminar.Enabled = false;
                MessageBox.Show("Cotización cargada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Cotización inexistente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIDProducto.Text))
            {
                MessageBox.Show("Ingrese el ID de producto", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                txtPrecio.Text = producto.Precio.ToString("C2", new CultureInfo("es-MX"));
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

        private void btnAgregar_Click(object sender, EventArgs e)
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

            var producto = managerProductos.buscar(idProducto);
            if (producto == null)
            {
                MessageBox.Show("Producto inexistente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int cantidad = (int)nudCantidad.Value;

            // Verificar stock disponible para la cantidad solicitada
            if (producto.Stock < cantidad)
            {
                MessageBox.Show("Stock insuficiente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Verificar si el producto ya está en la lista
            var detalleExistente = detallesVenta.FirstOrDefault(d => d.IDProducto == idProducto);

            if (detalleExistente != null)
            {
                // Verificar stock total (existente + nuevo)
                if (producto.Stock < detalleExistente.Cantidad + cantidad)
                {
                    MessageBox.Show("Stock insuficiente para la cantidad solicitada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                detalleExistente.Cantidad += cantidad;
            }
            else
            {
                detallesVenta.Add(new DetallesVentas
                {
                    IDProducto = idProducto,
                    Cantidad = cantidad
                });
            }

            CargarDetalles();
            CalcularTotales();
            LimpiarCamposProducto();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (tblVentas.CurrentRow != null && tblVentas.DataSource == tablaDetalles)
            {
                // Verificar que la fila seleccionada tenga datos
                if (tblVentas.CurrentRow.Cells["IDProducto"].Value != null)
                {
                    int idProducto = Convert.ToInt32(tblVentas.CurrentRow.Cells["IDProducto"].Value);
                    detallesVenta.RemoveAll(d => d.IDProducto == idProducto);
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
            if (detallesVenta.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. VERIFICAR PAGO
            if (string.IsNullOrEmpty(txtPagaCon.Text) || txtPagaCon.Text == "$0.00")
            {
                MessageBox.Show("Ingrese la cantidad con la que paga el cliente", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPagaCon.Focus();
                return;
            }

            // 2. VERIFICAR QUE ALCANCE
            decimal total = decimal.Parse(txtTotal.Text, NumberStyles.Currency, new CultureInfo("es-MX"));
            decimal pagaCon = decimal.Parse(txtPagaCon.Text, NumberStyles.Currency, new CultureInfo("es-MX"));

            if (pagaCon < total)
            {
                MessageBox.Show("El pago no alcanza para cubrir el total", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPagaCon.Focus();
                return;
            }

            // Si hay una cotización seleccionada, usar el método MODIFICADO
            if (cotizacionSeleccionada != null && ventaActual == null)
            {
                // VERIFICAR STOCK SOLO PARA COTIZACIONES
                foreach (var detalle in detallesVenta)
                {
                    var producto = managerProductos.buscar(detalle.IDProducto);
                    if (producto == null || producto.Stock < detalle.Cantidad)
                    {
                        MessageBox.Show($"Stock insuficiente para el producto {producto?.Nombre}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Crear venta con los detalles ACTUALES (no los originales de la cotización)
                var nuevaVenta = new Ventas
                {
                    Total = total, // Usar el total CALCULADO (con descuento si aplica)
                    Fecha = DateTime.Now,
                    IDCotizacion = cotizacionSeleccionada.IDCotizacion
                };

                if (managerVentas.Registrar(nuevaVenta, detallesVenta))
                {
                    // EN LUGAR DE ELIMINAR, MARCAR COMO "PAGADA"
                    cotizacionSeleccionada.Estado = "Pagada";
                    bool resultadoActualizacion = managerCotizaciones.Modificar(cotizacionSeleccionada, new List<DetallesCotizacion>());

                    if (resultadoActualizacion)
                    {
                        MessageBox.Show("Venta registrada y cotización marcada como Pagada", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Venta registrada pero error al actualizar estado de cotización", "Advertencia",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    LimpiarFormulario();
                    CargarVentas();
                }
                else
                {
                    MessageBox.Show("Error al registrar la venta", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Código original para ventas normales o modificación
                if (ventaActual == null)
                {
                    // VERIFICAR STOCK SOLO PARA NUEVAS VENTAS
                    foreach (var detalle in detallesVenta)
                    {
                        var producto = managerProductos.buscar(detalle.IDProducto);
                        if (producto == null || producto.Stock < detalle.Cantidad)
                        {
                            MessageBox.Show($"Stock insuficiente para el producto {producto?.Nombre}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // NUEVA VENTA NORMAL (sin cotización)
                    var nuevaVenta = new Ventas
                    {
                        Total = total,
                        Fecha = DateTime.Now,
                        IDCotizacion = null
                    };

                    if (managerVentas.Registrar(nuevaVenta, detallesVenta))
                    {
                        MessageBox.Show("Venta realizada exitosamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                        CargarVentas();
                    }
                    else
                    {
                        MessageBox.Show("Error al registrar la venta", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // MODIFICAR VENTA EXISTENTE - CON VALIDACIÓN DE CAMBIOS
                    var detallesOriginales = managerVentas.ObtenerDetalles(ventaActual.IDVenta);

                    // Verificar si hay cambios
                    bool hayCambios = false;

                    // Verificar cambio en total
                    if (ventaActual.Total != total)
                    {
                        hayCambios = true;
                    }
                    else
                    {
                        // Verificar cambios en detalles (solo si el total es igual)
                        if (detallesVenta.Count != detallesOriginales.Count)
                        {
                            hayCambios = true;
                        }
                        else
                        {
                            // Comparar cada detalle
                            for (int i = 0; i < detallesVenta.Count; i++)
                            {
                                var detalleNuevo = detallesVenta[i];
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
                        return; // ← Aquí se sale SIN verificar stock
                    }

                    // SOLO VERIFICAR STOCK SI HAY CAMBIOS
                    foreach (var detalle in detallesVenta)
                    {
                        var producto = managerProductos.buscar(detalle.IDProducto);
                        if (producto == null)
                        {
                            MessageBox.Show($"Producto {detalle.IDProducto} no encontrado", "Error",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Encontrar la cantidad original de este producto
                        var detalleOriginal = detallesOriginales.FirstOrDefault(d => d.IDProducto == detalle.IDProducto);
                        int cantidadOriginal = detalleOriginal?.Cantidad ?? 0;

                        // Calcular la diferencia de stock necesaria
                        int diferenciaStock = detalle.Cantidad - cantidadOriginal;

                        // Verificar si hay suficiente stock para la diferencia
                        if (diferenciaStock > 0 && producto.Stock < diferenciaStock)
                        {
                            MessageBox.Show($"Stock insuficiente para modificar el producto {producto.Nombre}. " +
                                          $"Se necesitan {diferenciaStock} unidades adicionales, pero solo hay {producto.Stock} disponibles",
                                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Confirmar antes de modificar
                    DialogResult confirm = MessageBox.Show(
                        "¿Desea modificar esta venta?",
                        "Confirmar modificación",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (confirm != DialogResult.Yes)
                    {
                        LimpiarFormulario();
                        return;
                    }

                    ventaActual.Total = total;

                    if (managerVentas.Modificar(ventaActual, detallesVenta))
                    {
                        MessageBox.Show("Datos modificados exitosamente", "Éxito",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                        CargarVentas();
                    }
                    else
                    {
                        MessageBox.Show("Error al modificar la venta", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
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
                    txtSubtotal.Text = (producto.Precio * cantidad).ToString("C2", new CultureInfo("es-MX"));
                }
            }
        }

        private void txtPagaCon_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.numberKeyPress(e);
        }

        private void txtIDProducto_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.numberKeyPress(e);
        }

        private void txtIDVenta_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.numberKeyPress(e);
        }

        private void txtIDCotizacion_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.numberKeyPress(e);
        }

        private void CargarVentas()
        {
            // Configurar DataGridView para mostrar ventas
            tblVentas.DataSource = null;
            tblVentas.Columns.Clear();

            // Agregar columnas para ventas
            tblVentas.Columns.Add("IDVenta", "ID Venta");
            tblVentas.Columns.Add("Total", "Total");
            tblVentas.Columns.Add("Fecha", "Fecha");
            tblVentas.Columns.Add("IDCotizacion", "ID Cotización");

            var ventas = managerVentas.Buscar();

            if (tblVentas.Rows.Count > 0)
            {
                tblVentas.Rows.Clear();
            }

            foreach (var venta in ventas)
            {
                tblVentas.Rows.Add(
                    venta.IDVenta,
                    venta.Total.ToString("C2", new CultureInfo("es-MX")),
                    venta.Fecha.ToString("dd/MM/yyyy"),
                    venta.IDCotizacion?.ToString() ?? "N/A"
                );
            }
        }

        private void CalcularTotales()
        {
            decimal subtotal = 0;

            foreach (DataRow row in tablaDetalles.Rows)
            {
                subtotal += Convert.ToDecimal(row["Subtotal"]);
            }

            txtSubtotal.Text = subtotal.ToString("C2", new CultureInfo("es-MX"));

            decimal descuento = 0;
            if (chkDescuento.Checked)
            {
                descuento = subtotal * 0.10m; // 10% de descuento
            }

            txtDescuento.Text = descuento.ToString("C2", new CultureInfo("es-MX"));

            decimal total = subtotal - descuento;
            txtTotal.Text = total.ToString("C2", new CultureInfo("es-MX"));

            CalcularCambio();
        }

        private void CalcularCambio()
        {
            if (decimal.TryParse(txtPagaCon.Text, out decimal pagaCon))
            {
                if (decimal.TryParse(txtTotal.Text, NumberStyles.Currency, new CultureInfo("es-MX"), out decimal total))
                {
                    decimal cambio = pagaCon - total;
                    txtCambio.Text = cambio >= 0 ? cambio.ToString("C2", new CultureInfo("es-MX")) : "0.00";
                }
                else
                {
                    txtCambio.Text = "0.00";
                }
            }
            else
            {
                txtCambio.Text = "0.00";
            }
        }

        private void LimpiarFormulario()
        {
            ventaActual = null;
            cotizacionSeleccionada = null;
            detallesVenta.Clear();
            txtIDVenta.Clear();
            txtIDCotizacion.Clear();
            LimpiarCamposProducto();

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
            btnAgregar.Enabled = true;
            btnEliminar.Enabled = true;
            CargarVentas();
        }

        private void LimpiarCamposProducto()
        {
            txtIDProducto.Clear();
            txtProducto.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            nudCantidad.Value = 1;
        }

        private void txtPagaCon_TextChanged(object sender, EventArgs e)
        {
            CalcularCambio();
        }

        private void txtIDCotizacion_TextChanged(object sender, EventArgs e)
        {
           
        }
    }
}
