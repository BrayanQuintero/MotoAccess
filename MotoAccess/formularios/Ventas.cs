using InterfazCotizacion;
using InterfazProductos;
using MotoAccess;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace InterfazVenta
{
    public partial class frmVentas : Form
    {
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

        }

        private void btnBuscarCotizacion_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {

        }

        private void chkDescuento_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
