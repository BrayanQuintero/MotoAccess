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
    public partial class frmCategorias : Form
    {
        public frmCategorias()
        {
            InitializeComponent();
        }

        private void Categorias_Load(object sender, EventArgs e)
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

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblFecha.Text = $"Fecha: {Utilidades.ObtenerFechaActual()}";
            lblHora.Text = $"Hora: {Utilidades.ObtenerHoraActual()}";
        }
    }
}
