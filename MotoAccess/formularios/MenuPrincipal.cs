using System;
using System.Drawing;
using System.Windows.Forms;
using Formulario1;
using InterfazCotizacion;
using InterfazProductos;
using InterfazVenta;
using MotoAccess.entidades;

namespace MotoAccess
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
            this.lblNombreUsuario.Text = Sesion.usuarioActual.nombre;
            mostrarPorRoles();
        }

        private void mostrarPorRoles() {
            switch (Sesion.usuarioActual.rol) {
                case "Gerente": 
                    break;
                case "Almacenista":
                    this.btnReportes.Visible = false;
                    this.btnVentas.Visible = false;
                    this.btnCotizaciones.Visible = false;
                    this.btnUsuarios.Visible = false;
                    this.btnProductos.Location = new Point(0, 99);
                    this.btnCategorias.Location = new Point(0, 163);
                    break;
                case "Encargado de caja":
                    this.btnProductos.Visible = false;
                    this.btnCategorias.Visible = false;
                    this.btnUsuarios.Visible = false;
                    this.btnReportes.Visible = false;
                    break;
            }
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {
            try
            {
                var ubicacion = Utilidades.ObtenerUbicacion();
                lblUbicacion.Text = $"Ubicación: {ubicacion.city}, {ubicacion.regionName}";
            }
            catch
            {
                lblUbicacion.Text = "Ubicación no disponible";
            }
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            frmUsuarios usuarios = new frmUsuarios();
            usuarios.Owner = this;
            usuarios.Show();
            this.Hide();
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            frmVentas ventas = new frmVentas();
            ventas.Owner = this;
            ventas.Show();
            this.Hide();
        }

        private void btnCotizaciones_Click(object sender, EventArgs e)
        {
            frmCategorias categorias = new frmCategorias();
            categorias.Owner = this;
            categorias.Show();
            this.Hide();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            frmProductos productos = new frmProductos();
            productos.Owner = this;
            productos.Show();
            this.Hide();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            frmReportes reportes = new frmReportes();
            reportes.Show();
            this.Hide();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }

        private void MenuPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblFecha.Text = $"Fecha: {Utilidades.ObtenerFechaActual()}";
            lblHora.Text = $"Hora: {Utilidades.ObtenerHoraActual()}";
        }

        private void btnCategorias_MouseClick(object sender, MouseEventArgs e)
        {
            frmCategorias categorias = new frmCategorias();
            categorias.Owner = this;
            categorias.Show();
            this.Hide();
        }

        private void btnCotizaciones_MouseClick(object sender, MouseEventArgs e)
        {
            frmCotizaciones cotizaciones = new frmCotizaciones();
            cotizaciones.Owner = this;
            cotizaciones.Show();
            this.Hide();
        }

        private void lblHora_Click(object sender, EventArgs e)
        {

        }
    }
}
