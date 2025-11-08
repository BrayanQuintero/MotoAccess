using MotoAccess;
using System;
using System.Windows.Forms;

namespace InterfazVenta
{
    public partial class frmVentas : Form
    {
        public frmVentas()
        {
            InitializeComponent();
        }

        private void lblInicio_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Hide();
        }

        private void Ventas_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Owner.Show();
            this.Hide();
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

    }
}
