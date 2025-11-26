using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using InterfazCotizacion;
using InterfazProductos;
using InterfazVenta;
using MotoAccess.clases;
using MotoAccess.entidades;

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
        private clsUsuarios usuariosManager;
        private TextBoxEvent textBoxEvent;
        private int idBtnBuscar = -1024;
        public frmUsuarios()
        {
            InitializeComponent();
            // Desactivar la X (cerrar)
            IntPtr hMenu = GetSystemMenu(this.Handle, false);
            RemoveMenu(hMenu, SC_CLOSE, MF_BYCOMMAND);  // Esto desactiva la X
            usuariosManager = new clsUsuarios();
            mostrarPorRoles();
            llenarTabla();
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

        private void llenarTabla()
        {
            tblUsuarios.Columns.Clear();
            List<Usuarios> usuarios = usuariosManager.buscar();
            tblUsuarios.DataSource = usuarios;
            // Configurar el evento para mostrar asteriscos
            tblUsuarios.CellFormatting += (sender, e) =>
            {
                if (e.ColumnIndex >= 0 &&
                    tblUsuarios.Columns[e.ColumnIndex].Name == "contraseña" &&
                    e.Value != null)
                {
                    e.Value = new string('•', 8); // ← Muestra: ••••••••
                }
            };
        }

        private bool validarDatos()
        {
            List<TextBox> txt = new List<TextBox> {
                this.txtNombre,
                this.txtEmail,
                this.txtContraseña
            };

            foreach (var item in txt)
            {
                if (item.Text.Trim().Equals(String.Empty))
                {
                    string campo = item.Name.Replace("txt", "");
                    MessageBox.Show($"El campo {campo} está vacío", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            // Validar que se haya seleccionado un rol
            if (!rbtnGerente.Checked && !rbtnAlmacenista.Checked && !rbtnEncargadoCaja.Checked)
            {
                MessageBox.Show("Selecciona un rol", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void limpiar()
        {
            this.txtBuscarUsuario.Text = String.Empty;
            this.txtNombre.Text = String.Empty;
            this.txtEmail.Text = String.Empty;
            this.txtContraseña.Text = String.Empty;

            // Limpiar radio buttons
            rbtnGerente.Checked = false;
            rbtnAlmacenista.Checked = false;
            rbtnEncargadoCaja.Checked = false;

            // Limpiar checkboxes de permisos
            foreach (Control control in grBPermisos.Controls)
            {
                if (control is CheckBox checkBox)
                {
                    checkBox.Checked = false;
                }
            }

            this.btnRegistrar.BackColor = Color.Green;
            this.btnRegistrar.Text = "Registrar";
            this.idBtnBuscar = -1024;
        }

        private string ObtenerRolSeleccionado()
        {
            if (rbtnGerente.Checked) return "Gerente";
            if (rbtnAlmacenista.Checked) return "Almacenista";
            if (rbtnEncargadoCaja.Checked) return "Encargado de caja";
            return "";
        }

        private string ObtenerPermisosSeleccionados()
        {
            List<string> permisos = new List<string>();
            foreach (Control control in grBPermisos.Controls)
            {
                if (control is CheckBox checkBox && checkBox.Checked)
                {
                    permisos.Add(checkBox.Text);
                }
            }
            return string.Join(",", permisos);
        }

        private void ConfigurarPermisosPorRol(string rol)
        {
            // Limpiar todos los checkboxes primero
            foreach (Control control in grBPermisos.Controls)
            {
                if (control is CheckBox checkBox)
                {
                    checkBox.Checked = false;
                }
            }

            // Configurar permisos según el rol
            switch (rol)
            {
                case "Encargado de caja":
                    chkVentas.Checked = true;
                    chkCotizaciones.Checked = true;
                    break;
                case "Almacenista":
                    chkCategorias.Checked = true;
                    chkProductos.Checked = true;
                    break;
                case "Gerente":
                    // Marcar todos los checkboxes para Gerente
                    foreach (Control control in grBPermisos.Controls)
                    {
                        if (control is CheckBox checkBox)
                        {
                            checkBox.Checked = true;
                        }
                    }
                    break;
            }
        }

        private bool EsNombreValido(string nombre)
        {
            nombre = nombre.Trim();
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
            if (!validarDatos()) return;

            // Validar nombre
            if (!EsNombreValido(txtNombre.Text))
            {
                MessageBox.Show("El nombre solo puede contener letras y un espacio entre palabras", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar email directamente con tu método (sin modificar el texto)
            if (!textBoxEvent.comprobarFormatoEmail(txtEmail.Text.Trim()))
            {
                MessageBox.Show("El formato del email no es válido", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Obtener rol y permisos
            string rol = ObtenerRolSeleccionado();
            string permisos = rol == "Gerente" ? "Todos" : ObtenerPermisosSeleccionados();

            // Crear objeto usuario - guardar email en minúsculas internamente
            Usuarios usuario = new Usuarios
            {
                nombre = this.txtNombre.Text.Trim(),
                email = this.txtEmail.Text.Trim(), 
                contraseña = this.txtContraseña.Text,
                rol = rol,
                permisos = permisos,
                FechaRegistro = DateTime.Now
            };

            // El resto del código permanece igual...
            if (this.btnRegistrar.Text.Equals("Registrar"))
            {
                if (usuariosManager.registrar(usuario))
                {
                    MessageBox.Show("Usuario registrado", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    llenarTabla();
                }
                else
                {
                    MessageBox.Show("Error al registrar el usuario - El email ya existe", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (this.btnRegistrar.Text.Equals("Modificar"))
            {
                // Buscar el usuario original en base de datos
                var usuarioOriginal = usuariosManager.buscar(idBtnBuscar);
                if (usuarioOriginal == null)
                {
                    MessageBox.Show("No se encontró el usuario para modificar.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Verificar si hay cambios
                bool hayCambios =
                    usuario.nombre != usuarioOriginal.nombre ||
                    usuario.email != usuarioOriginal.email ||
                    usuario.contraseña != usuarioOriginal.contraseña ||
                    usuario.rol != usuarioOriginal.rol ||
                    usuario.permisos != usuarioOriginal.permisos;

                if (!hayCambios)
                {
                    limpiar();
                    return;
                }
                // Confirmar antes de modificar
                DialogResult confirm = MessageBox.Show(
                    "¿Desea modificar este usuario?",
                    "Confirmar modificación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm != DialogResult.Yes)
                {
                    limpiar();
                    return;
                }

                usuario.idusuario = idBtnBuscar;
                if (usuariosManager.modificar(usuario))
                {
                    MessageBox.Show("Datos modificados exitosamente", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    llenarTabla();
                }
                else
                {
                    MessageBox.Show("Error al modificar el usuario - El email ya está en uso", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            limpiar();
            llenarTabla();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (this.idBtnBuscar == -1024)
            {
                MessageBox.Show("Ingresa el usuario primero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Desea eliminar este usuario?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                if (usuariosManager.eliminar(idBtnBuscar))
                {
                    MessageBox.Show("Usuario eliminado exitosamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al eliminar el usuario", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            limpiar();
            llenarTabla();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void btnBuscarUsuario_Click(object sender, EventArgs e)
        {
            int IDusuario;
            if (!int.TryParse(this.txtBuscarUsuario.Text, out IDusuario))
            {
                string campo = txtBuscarUsuario.Name.Replace("txt", "");
                MessageBox.Show($"El campo {campo} no es un numero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Usuarios usuario = usuariosManager.buscar(IDusuario);
            if (usuario == null)
            {
                MessageBox.Show("Usuario inexistente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            idBtnBuscar = IDusuario;

            this.txtNombre.Text = usuario.nombre;
            this.txtEmail.Text = usuario.email;
            this.txtContraseña.Text = usuario.contraseña;

            // Cargar el rol (seleccionar el radio button correspondiente)
            switch (usuario.rol)
            {
                case "Gerente":
                    rbtnGerente.Checked = true;
                    break;
                case "Almacenista":
                    rbtnAlmacenista.Checked = true;
                    break;
                case "Encargado de caja":
                    rbtnEncargadoCaja.Checked = true;
                    break;
            }

            // Cargar los permisos
            if (!string.IsNullOrEmpty(usuario.permisos))
            {
                if (usuario.permisos == "Todos")
                {
                    // Si es "Todos", marcar todos los checkboxes
                    foreach (Control control in grBPermisos.Controls)
                    {
                        if (control is CheckBox checkBox)
                        {
                            checkBox.Checked = true;
                        }
                    }
                }
                else
                {
                    // Si no es "Todos", marcar solo los permisos específicos
                    string[] permisosArray = usuario.permisos.Split(',');
                    foreach (Control control in grBPermisos.Controls)
                    {
                        if (control is CheckBox checkBox)
                        {
                            checkBox.Checked = permisosArray.Contains(checkBox.Text.Trim());
                        }
                    }
                }
            }

            this.btnRegistrar.BackColor = Color.Orange;
            this.btnRegistrar.Text = "Modificar";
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

        private void rbtnGerente_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnGerente.Checked)
                ConfigurarPermisosPorRol("Gerente");
        }

        private void rbtnAlmacenista_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnAlmacenista.Checked)
                ConfigurarPermisosPorRol("Almacenista");
        }

        private void rbtnEncargadoCaja_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnEncargadoCaja.Checked)
                ConfigurarPermisosPorRol("Encargado de caja");
        }

        private void txtBuscarUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            textBoxEvent.numberKeyPress(e); 
        }
    }
}
