using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using InterfazCotizacion;
using InterfazProductos;
using InterfazVenta;

namespace MotoAccess
{
    public partial class frmUsuarios : Form
    {
        // Importar la API de Windows para modificar los botones
        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        [DllImport("user32.dll")]
        private static extern bool RemoveMenu(IntPtr hMenu, uint uPosition, uint uFlags);

        private const uint MF_BYCOMMAND = 0x00000000;
        private const uint SC_CLOSE = 0xF060;

        public frmUsuarios()
        {
            InitializeComponent();
            // Desactivar la X (cerrar)
            IntPtr hMenu = GetSystemMenu(this.Handle, false);
            RemoveMenu(hMenu, SC_CLOSE, MF_BYCOMMAND);  // Esto desactiva la X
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

        private void Usuarios_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // Finalmente, llamar a Application.Exit() para asegurarnos de que la aplicación se cierre
                Console.WriteLine("Cerrado por x desde usuarios");
                Application.Exit();
            }
            else
            {
                e.Cancel = true;  // Cancela el cierre si no fue por la "X" (es decir, por código)
            }
        }

        private void lblMenuInicio_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(this.lblMenuInicio);
        }

        private void lblMenuInicio_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(this.lblMenuInicio);
        }

        private void lblMenuVentas_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(this.lblMenuVentas);
        }

        private void lblMenuVentas_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(this.lblMenuVentas);
        }

        private void lblMenuCotizaciones_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(this.lblMenuCotizaciones);
        }

        private void lblMenuCotizaciones_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(this.lblMenuCotizaciones);
        }

        private void lblMenuProductos_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(this.lblMenuProductos);
        }

        private void lblMenuProductos_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(this.lblMenuProductos);
        }

        private void lblMenuCategorias_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(this.lblMenuCategorias);
        }

        private void lblMenuCategorias_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(this.lblMenuCategorias);
        }

        private void lblMenuReportes_MouseEnter(object sender, EventArgs e)
        {
            mouseEnterMenu(this.lblMenuReportes);
        }

        private void lblMenuReportes_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveMenu(this.lblMenuReportes);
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

        private void lblMenuReportes_Click(object sender, EventArgs e)
        {
            frmReportes reportes = new frmReportes();
            this.Close();
            reportes.Show();
        }



        private void Form5_Load(object sender, EventArgs e)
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

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
