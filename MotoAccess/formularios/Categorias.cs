using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using InterfazCotizacion;
using InterfazProductos;
using InterfazVenta;
using MotoAccess.clases;



namespace MotoAccess
{
	public partial class frmCategorias : Form
	{
		private clsCategorias categoria;
		private List<TextBox> listTextBox;
		private List<Label> ListLabel;
		private TextBoxEvent textBoxEvent;

		// Importar la API de Windows para modificar los botones
		[DllImport("user32.dll")]
		private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

		[DllImport("user32.dll")]
		private static extern bool RemoveMenu(IntPtr hMenu, uint uPosition, uint uFlags);

		private const uint MF_BYCOMMAND = 0x00000000;
		private const uint SC_CLOSE = 0xF060;

		public frmCategorias()
		{
			InitializeComponent();
			// Desactivar la X (cerrar)
			IntPtr hMenu = GetSystemMenu(this.Handle, false);
			RemoveMenu(hMenu, SC_CLOSE, MF_BYCOMMAND);  // Esto desactiva la X
			mostrarPorRoles();

			//inicializar lista
			listTextBox = new List<TextBox> { txtNombreCategoria };
			ListLabel = new List<Label> { lblNombreCategoria };

			//Iniciar categoria
			categoria = new clsCategorias(listTextBox, ListLabel, tblCategorias, txtBuscarCategoria
				, btnGuardar);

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

		private bool EsNombreValido(string nombre)
		{
			//quitar espacios al inicio y final
			nombre = nombre.Trim();

			//validar que solo tenga letras y, opcionalmente tenga un solo espacio entre palabras
			return System.Text.RegularExpressions.Regex.IsMatch(
				nombre, @"^([A-Za-zÁÉÍÓÚáéíóúÑñ]+(?: [A-Za-zÁÉÍÓÚáéíóúÑñ]+)*)$"
				);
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

		private void frmCategorias_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.UserClosing)
			{
				// Finalmente, llamar a Application.Exit() para asegurarnos de que la aplicación se cierre
				Console.WriteLine("Cerrado por x desde categorias");
				Application.Exit();
			}
			else
			{
				e.Cancel = true;  // Cancela el cierre si no fue por la "X" (es decir, por código)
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

		private void Categorias_Load(object sender, EventArgs e)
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

		private void btnGuardar_Click(object sender, EventArgs e)
		{
            if (string.IsNullOrWhiteSpace(txtNombreCategoria.Text))
            {
                MessageBox.Show("Debe ingresar un nombre de categoría.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (btnGuardar.Text == "Registrar")
                categoria.Accion("registrar");
            else
                categoria.Accion("modificar");


        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            categoria.Accion("eliminar");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            categoria.Accion("buscar");
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            categoria.Accion("limpiar");
        }

        private void txtNombreCategoria_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMenuCategorias_Click(object sender, EventArgs e)
        {

        }

        private void txtBuscarCategoria_KeyPress(object sender, KeyPressEventArgs e)
        {
			textBoxEvent.numberKeyPress(e);
        }

        private void txtBuscarCategoria_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNombreCategoria_KeyPress(object sender, KeyPressEventArgs e)
        {
			textBoxEvent.textKeyPress(e);
        }
    }
}
