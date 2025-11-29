using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using InterfazCotizacion;
using InterfazProductos;
using InterfazVenta;
using MotoAccess.clases;
using MotoAccess.entidades;



namespace MotoAccess
{
	public partial class frmCategorias : Form
	{
        private clsCategorias categoriasManager;
        private TextBoxEvent textBoxEvent;
        private int idBtnBuscar = -1024;
        private DateTime fechaOriginal;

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

            categoriasManager = new clsCategorias();
            textBoxEvent = new TextBoxEvent();
            cargarCategorias();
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

        private bool validarDatos()
        {
            // Solo validar campos esenciales para guardar
            if (this.txtNombreCategoria.Text.Trim().Equals(String.Empty))
            {
                MessageBox.Show("El campo Nombre está vacío", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            ////ELIMINAR
            //if (!EsNombreValido(this.txtNombreCategoria.Text))
            //{
            //    MessageBox.Show("El nombre solo debe contener letras y un espacio entre palabras", "Error",
            //                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return false;
            //}

            return true;
        }

        private bool EsNombreValido(string nombre)
        {
            nombre = nombre.Trim();
            return System.Text.RegularExpressions.Regex.IsMatch(
                nombre, @"^([A-Za-zÁÉÍÓÚáéíóúÑñ]+(?: [A-Za-zÁÉÍÓÚáéíóúÑñ]+)*)$"
            );
        }

        private bool validarNumeros()
        {

            //ELIMINAR
            // Solo validar el campo de búsqueda cuando se use para buscar
            //if (!string.IsNullOrEmpty(txtBuscarCategoria.Text) &&
            //    !int.TryParse(this.txtBuscarCategoria.Text, out int numero))
            //{
            //    MessageBox.Show("El campo ID de búsqueda no es un número válido", "Error",
            //                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return false;
            //}

            return true;
        }

        private void cargarCategorias()
        {
            // Si tienes un DataGridView para mostrar categorías
            if (tblCategorias != null)
            {
                tblCategorias.Columns.Clear();
                List<Categorias> categorias = categoriasManager.Buscar();
                tblCategorias.DataSource = categorias;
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


        private void frmCategorias_FormClosing(object sender, FormClosingEventArgs e)
		{
            //DUDOSO
			//if (e.CloseReason == CloseReason.UserClosing)
			//{
			//	// Finalmente, llamar a Application.Exit() para asegurarnos de que la aplicación se cierre
			//	Console.WriteLine("Cerrado por x desde categorias");
			//	Application.Exit();
			//}
			//else
			//{
			//	e.Cancel = true;  // Cancela el cierre si no fue por la "X" (es decir, por código)
			//}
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
            if (!validarDatos()) { return; }

            Categorias categoria = new Categorias
            {
                // Para registrar, el ID se genera automáticamente en la base de datos
                // No necesitamos ID para registrar, solo para modificar
                Nombre = this.txtNombreCategoria.Text.Trim(),
                FechaRegistro = DateTime.Now
            };

            if (this.btnGuardar.Text.Equals("Registrar"))
            {
                if (categoriasManager.Registrar(categoria))
                {
                    MessageBox.Show("Categoría registrada", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarCategorias();
                }
                else
                {
                    MessageBox.Show("La categoría ya existe", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (this.btnGuardar.Text.Equals("Modificar"))
            {
                //DUDOSO
                // Buscar la categoría original en base de datos
                var categoriaOriginal = categoriasManager.Buscar(idBtnBuscar);
                if (categoriaOriginal == null)
                {
                    MessageBox.Show("Categoría inexistente.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Verificar si hay cambios (similar a productos)
                bool hayCambios = categoria.Nombre != categoriaOriginal.Nombre;

                if (!hayCambios)
                {
                    limpiar();
                    return;
                }

                // Confirmar antes de modificar (similar a productos)
                DialogResult confirm = MessageBox.Show(
                    "¿Desea modificar esta categoría?",
                    "Confirmar modificación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm != DialogResult.Yes)
                {
                    limpiar();
                    return;
                }

                categoria.IDCategoria = idBtnBuscar;
                categoria.FechaRegistro = fechaOriginal; // Mantener fecha original

                if (categoriasManager.Modificar(categoria))
                {
                    MessageBox.Show("Datos modificados exitosamente", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarCategorias();
                }
                else
                {
                    MessageBox.Show("La categoría ya existe", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            limpiar();
            cargarCategorias();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (this.idBtnBuscar == -1024)
            {
                MessageBox.Show("Ingresa el ID de la categoría", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Desea eliminar esta categoría?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                // CAMBIO: Usar Eliminar en lugar de eliminar
                if (categoriasManager.Eliminar(idBtnBuscar))
                {
                    MessageBox.Show("Datos eliminados exitosamente", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al eliminar la categoría", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            limpiar();
            cargarCategorias();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!validarNumeros()) { return; }

            int IDCategoria;
            if (!int.TryParse(this.txtBuscarCategoria.Text, out IDCategoria))
            {
                MessageBox.Show("Ingrese el ID de la categoría", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Categorias categoria = categoriasManager.Buscar(IDCategoria);
            if (categoria == null)
            {
                MessageBox.Show("Categoría inexistente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            idBtnBuscar = IDCategoria;
            fechaOriginal = categoria.FechaRegistro;

            // Llenar solo el campo de nombre (el ID ya está en txtBuscarCategoria)
            this.txtNombreCategoria.Text = categoria.Nombre;
            this.btnGuardar.BackColor = Color.Orange;
            this.btnGuardar.Text = "Modificar";
        }

        private void limpiar()
        {
            this.txtBuscarCategoria.Text = String.Empty;
            this.txtNombreCategoria.Text = String.Empty;

            this.btnGuardar.BackColor = Color.Green;
            this.btnGuardar.Text = "Registrar";

            this.idBtnBuscar = -1024;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
           limpiar();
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
