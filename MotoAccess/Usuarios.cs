using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MotoAccess
{
    public partial class frmUsuarios : Form
    {
        public frmUsuarios()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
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

        private void btnAgregar_Click(object sender, EventArgs e)
        {

        }

        private void lblInicio_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Hide();
        }

        private void Usuarios_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Owner.Show();
            this.Hide();
        }

        private void lblInicio_MouseHover(object sender, EventArgs e)
        {
        }

        private void lblInfoUsuario_Click(object sender, EventArgs e)
        {

        }

        private void lblContraseña_Click(object sender, EventArgs e)
        {

        }

        private void grBPermisos_Enter(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }

        private void lblMenuUsuarios_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblFecha.Text = $"Fecha: {Utilidades.ObtenerFechaActual()}";
            lblHora.Text = $"Hora: {Utilidades.ObtenerHoraActual()}";
        }

        private void lblMenuReportes_Click(object sender, EventArgs e)
        {

        }

        private void lblFecha_Click(object sender, EventArgs e)
        {

        }

        private void lblHora_Click(object sender, EventArgs e)
        {

        }

        private void lblUbicacion_Click(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {

        }

        private void rdbAlmacenista_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdbEncargadoCaja_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdbGerente_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscarUsuario_Click(object sender, EventArgs e)
        {

        }

        private void chkProductos_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkUsuarios_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkCotizaciones_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkCategorias_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkReportes_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkVentas_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
