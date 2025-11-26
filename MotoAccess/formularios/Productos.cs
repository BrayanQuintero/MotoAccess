using InterfazCotizacion;
using InterfazVenta;
using MotoAccess;
using MotoAccess.clases;
using MotoAccess.entidades;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;


namespace InterfazProductos
{
    public partial class frmProductos : Form
    {

        // Importar la API de Windows para modificar los botones
        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        [DllImport("user32.dll")]
        private static extern bool RemoveMenu(IntPtr hMenu, uint uPosition, uint uFlags);

        private const uint MF_BYCOMMAND = 0x00000000;
        private const uint SC_CLOSE = 0xF060;
        private clsProductos productosManager;
        private clsCategorias categoriasManager;
        private UploadImage uploadImage;
        private int idBtnBuscar = -1024;
        private TextBoxEvent textBoxEvent;

        public frmProductos()
        {
            InitializeComponent();
            // Desactivar la X (cerrar)
            IntPtr hMenu = GetSystemMenu(this.Handle, false);
            RemoveMenu(hMenu, SC_CLOSE, MF_BYCOMMAND);  // Esto desactiva la X
            mostrarPorRoles();
            productosManager = new clsProductos();
            categoriasManager = new clsCategorias();
            uploadImage = new UploadImage();
            cargarCategorias();
            llenarTabla();
            this.txtIDProducto.Enabled = true;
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

        private void Productos_FormClosing(object sender, FormClosingEventArgs e)
        {
            //¿Se usa?
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // Finalmente, llamar a Application.Exit() para asegurarnos de que la aplicación se cierre
                Console.WriteLine("Cerrado por x desde productos");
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




        private void Productos_Load(object sender, EventArgs e)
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

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!validarDatos()) { return; }
            if (!validarNumeros()) { return; }

            var foto = uploadImage.ImageToByte(this.pbxProducto.Image);
            Productos producto = new Productos
            {
                IDProducto = int.Parse(this.txtIDProducto.Text),
                Nombre = this.txtNombre.Text,
                IDCategoria = (int)this.cmbCategoria.SelectedValue,
                Precio = int.Parse(this.txtPrecio.Text),
                Stock = int.Parse(this.txtStock.Text),
                FechaRegistro = DateTime.Now,
                Foto = foto
            };

            if (this.btnRegistrar.Text.Equals("Registrar"))
            {

                if (productosManager.registrar(producto))
                {
                    MessageBox.Show("Producto registrado", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    llenarTabla();
                }
                else
                {
                    MessageBox.Show("Error al registrar el producto", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (this.btnRegistrar.Text.Equals("Modificar"))
            {
                // Buscar el producto original en base de datos
                var productoOriginal = productosManager.buscar(idBtnBuscar);
                if (productoOriginal == null)
                {
                    MessageBox.Show("No se encontró el producto para modificar.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Verificar si hay cambios
                bool hayCambios =
                    producto.Nombre != productoOriginal.Nombre ||
                    producto.IDCategoria != productoOriginal.IDCategoria ||
                    producto.Precio != productoOriginal.Precio ||
                    producto.Stock != productoOriginal.Stock ||
                    !foto.SequenceEqual(productoOriginal.Foto ?? new byte[0]); // comparar imagen

                if (!hayCambios)
                {
                    limpiar();
                    return;
                }

                // Confirmar antes de modificar
                DialogResult confirm = MessageBox.Show(
                    "¿Desea modificar este producto?",
                    "Confirmar modificación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm != DialogResult.Yes)
                {
                    limpiar();
                    return;
                }

                producto.IDProducto = idBtnBuscar;
                if (productosManager.modificar(producto))
                {
                    MessageBox.Show("Datos modificados exitosamente", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    llenarTabla();
                }
                else
                {
                    MessageBox.Show("Error al modificar el producto", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            limpiar();
            llenarTabla();
        }

        private bool validarDatos()
        {
            List<TextBox> txt = new List<TextBox> {
                this.txtIDProducto,
                this.txtNombre,
                this.txtPrecio,
                this.txtStock
                };

            foreach (var item in txt)
            {
                if (item.Text.Trim().Equals(String.Empty)) {
                    string campo = item.Name.Replace("txt", "");
                    MessageBox.Show($"El campo {campo} esta vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            if (this.pbxProducto.Image == null) {
                MessageBox.Show("Ingresa una imagen", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (this.cmbCategoria.SelectedValue == null) {
                MessageBox.Show("Selecciona una categoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private bool validarNumeros() {
            if (!int.TryParse(this.txtPrecio.Text, out int numero)) {
                string campo = txtPrecio.Name.Replace("txt", "");
                MessageBox.Show($"El campo {campo} no es un numero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!int.TryParse(this.txtStock.Text, out int numero2)) {
                string campo = txtStock.Name.Replace("txt", "");
                MessageBox.Show($"El campo {campo} no es un numero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!int.TryParse(this.txtIDProducto.Text, out int numero3))
            {
                string campo = txtIDProducto.Name.Replace("txt", "");
                MessageBox.Show($"El campo {campo} no es un numero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void llenarTabla() {
            tblProductos.Columns.Clear();
            List<Productos> productos = productosManager.buscar();
            tblProductos.DataSource = productos;
            if (tblProductos.Columns.Contains("Foto"))
            {
                tblProductos.Columns["Foto"].Visible = false;
            }
            /*
            if (tblProductos.Columns.Contains("categoria"))
            {
            }
            */
        }

        private void cargarCategorias() { 
            List<Categorias> categorias = categoriasManager.Buscar();

            this.cmbCategoria.DataSource = categorias;
            this.cmbCategoria.DisplayMember = "Nombre";
            this.cmbCategoria.ValueMember = "IDCategoria";
        }

        private void pbxProducto_Click(object sender, EventArgs e)
        {
            UploadImage uploadImage = new UploadImage();
            uploadImage.cargarImagen(this.pbxProducto);
        }

        private void limpiar() { 
            this.txtBuscar.Text = String.Empty;
            this.txtIDProducto.Text = String.Empty;
            this.txtNombre.Text = String.Empty;
            this.txtPrecio.Text = String.Empty;
            this.txtStock.Text = String.Empty;

            this.cmbCategoria.SelectedIndex = 0;
            this.pbxProducto.Image = null;
            this.btnRegistrar.BackColor = System.Drawing.Color.Green;
            this.btnRegistrar.Text = "Registrar";
            this.txtIDProducto.Enabled = true;
            this.idBtnBuscar = -1024;
        }

        private void btnBuscarIDProducto_Click(object sender, EventArgs e)
        {
            int IDProducto;
            if (!int.TryParse(this.txtBuscar.Text, out IDProducto))
            {
                string campo = txtBuscar.Name.Replace("txt", "");
                MessageBox.Show($"El campo {campo} no es un numero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Productos producto = productosManager.buscar(IDProducto);
            if (producto == null) {
                MessageBox.Show("Producto inexistente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            idBtnBuscar = IDProducto;
            
            this.txtIDProducto.Text = producto.IDProducto.ToString();
            this.txtNombre.Text = producto.Nombre;
            this.cmbCategoria.SelectedValue = producto.categoria.IDCategoria;
            this.txtStock.Text = producto.Stock.ToString();
            this.txtPrecio.Text = producto.Precio.ToString();
            this.pbxProducto.Image = uploadImage.byteArrayToImage(producto.Foto);

            this.btnRegistrar.BackColor = Color.Orange;
            this.btnRegistrar.Text = "Modificar";
            this.txtIDProducto.Enabled = false;

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (this.idBtnBuscar == -1024) {
                MessageBox.Show("Ingresa el IDProducto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Desea eliminar este producto?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes) {
                if (productosManager.eliminar(idBtnBuscar)) {
                    MessageBox.Show("Datos eliminados exitosamente", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else {
                    MessageBox.Show("Error al eliminar el producto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            limpiar();
            llenarTabla();
        }

        private void txtStock_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtStock_KeyPress(object sender, KeyPressEventArgs e)
        {
           textBoxEvent.numberKeyPress(e);
        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.numberKeyPress(e);
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.numberKeyPress(e);
        }

        private void txtIDProducto_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.numberKeyPress(e);
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMenuProductos_Click(object sender, EventArgs e)
        {

        }
    }
}
