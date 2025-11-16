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
    public partial class frmUsuarios : Form
    {
        private clsUsuarios usuariosManager;
        private List<TextBox> listTextBox;
        private List<Label> listLabel;
        private List<RadioButton> listRadio;
        private List<CheckBox> listCheckBox;
        private TextBoxEvent textBoxEvent;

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

            mostrarPorRoles();

            // Inicializar listas
            listTextBox = new List<TextBox> { txtNombre, txtEmail, txtContraseña };
            listLabel = new List<Label> { lblNombre, lblEmail, lblContraseña, lblPermisos, lblTotalUsuarios };
            listRadio = new List<RadioButton> { rbtnGerente, rbtnAlmacenista, rbtnEncargadoCaja };
            listCheckBox = new List<CheckBox> { chkVentas, chkProductos, chkCategorias,
                chkCotizaciones, chkUsuarios, checkBox1 };

            // Inicializar manager
            usuariosManager = new clsUsuarios(listTextBox, listLabel, tblUsuarios, listRadio, 
                listCheckBox, txtBuscarUsuario, btnRegistrar);

            // Asignar eventos a los RadioButtons
            rbtnGerente.CheckedChanged += (s, e) => {
                if (rbtnGerente.Checked) usuariosManager.RolSeleccionado("Gerente"); };
            rbtnAlmacenista.CheckedChanged += (s, e) => { 
                if (rbtnAlmacenista.Checked) usuariosManager.RolSeleccionado("Almacenista"); };
            rbtnEncargadoCaja.CheckedChanged += (s, e) => { 
                if (rbtnEncargadoCaja.Checked) usuariosManager.RolSeleccionado("Encargado de caja"); };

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
            // Quita espacios al inicio y final
            nombre = nombre.Trim();

            // Valida que tenga solo letras y, opcionalmente, un solo espacio entre palabras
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

        private void lblMenuUsuarios_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validar nombre antes de registrar o modificar
            if (!EsNombreValido(txtNombre.Text))
            {
                return;
            }
            // Eliminar espacios del email
            txtEmail.Text = txtEmail.Text.Trim();
            // Validar que no contenga espacios en medio
            if (txtEmail.Text.Contains(" "))
            {
                return;
            }
            // Si el botón está en modo “Registrar”, insertamos.
            if (btnRegistrar.Text == "Registrar")
                usuariosManager.Accion("registrar");
            else
                usuariosManager.Accion("modificar");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            usuariosManager.Accion("eliminar");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            usuariosManager.Accion("limpiar");
        }

        private void btnBuscarUsuario_Click(object sender, EventArgs e)
        {
            usuariosManager.Accion("buscarid");
        }

        private void txtBuscarUsuario_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.textKeyPress(e);
        }

        private void txtContraseña_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.passwordKeyPress(e);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void tblUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
