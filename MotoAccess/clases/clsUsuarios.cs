using LinqToDB;
using MotoAccess.entidades;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MotoAccess.clases
{
    public class clsUsuarios
    {
        private TextBoxEvent textBoxEvent;
        private List<TextBox> listTextBox;
        private List<Label> listLabel;
        private DataGridView dataGridView;
        private List<RadioButton> listRadio;
        private List<CheckBox> listCheckBox;
        private TextBox txtBuscarId;
        private Button btnRegistrar;

        private string accion = "insert";
        private int idUsuarioActual = 0;

        public clsUsuarios() { }
        public clsUsuarios(List<TextBox> listTextBox, List<Label> listLabel,
                           DataGridView dataGridView, List<RadioButton> listRadio,
                           List<CheckBox> listCheckBox, TextBox txtBuscarId, Button btnRegistrar)
        {
            textBoxEvent = new TextBoxEvent();
            this.listTextBox = listTextBox;
            this.listLabel = listLabel;
            this.dataGridView = dataGridView;
            this.listRadio = listRadio;
            this.listCheckBox = listCheckBox;
            this.txtBuscarId = txtBuscarId;
            this.btnRegistrar = btnRegistrar;

            dataGridView.AutoGenerateColumns = false;
            Limpiar();
        }

        public void Accion(string tipo)
        {
            switch (tipo.ToLower())
            {
                case "registrar":
                    accion = "insert";
                    RegistrarOActualizar();
                    break;

                case "modificar":
                    accion = "update";
                    RegistrarOActualizar();
                    break;

                case "eliminar":
                    EliminarUsuario();
                    break;

                case "buscar":
                    Buscar(txtBuscarId.Text.Trim());
                    break;

                case "buscarid":
                    BuscarPorId();
                    break;

                case "limpiar":
                    Limpiar();
                    break;

                default:
                    MessageBox.Show("Acción no reconocida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        #region REGISTRO / MODIFICACIÓN

        private void RegistrarOActualizar()
        {
            if (!ValidarFormulario()) return;

            try
            {
                using (var db = new Conexion())
                {
                    var datos = ObtenerDatosFormulario();

                    // Verificar si el email ya existe
                    var usuarioExistente = db._Usuario.FirstOrDefault(u => u.email == datos.email);

                    if (usuarioExistente != null && usuarioExistente.idusuario != idUsuarioActual)
                    {
                        MessageBox.Show("El Email ya existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        listTextBox[1].Focus();
                        return;
                    }

                    if (accion == "insert")
                    {
                        db.Insert(new Usuarios
                        {
                            nombre = datos.nombre,
                            email = datos.email,
                            contraseña = datos.contraseña,
                            rol = datos.rol,
                            permisos = datos.permisos,
                            FechaRegistro = DateTime.Now
                        });

                        MessageBox.Show("Usuario registrado correctamente",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else // UPDATE
                    {
                        var usuario = db._Usuario.FirstOrDefault(u => u.idusuario == idUsuarioActual);
                        if (usuario == null)
                        {
                            MessageBox.Show("Usuario no encontrado para actualizar",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Comparar si no hubo ningún cambio
                        bool sinCambios =
                            usuario.nombre == datos.nombre &&
                            usuario.email == datos.email &&
                            usuario.contraseña == datos.contraseña &&
                            usuario.rol == datos.rol &&
                            usuario.permisos == datos.permisos;

                        if (sinCambios)
                        {
                            MessageBox.Show("No se detectaron cambios en los datos del usuario.",
                                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Limpiar();
                            return;
                        }

                        // 🔹 Mostrar mensaje de confirmación antes de modificar
                        var confirmacion = MessageBox.Show(
                            "¿Deseas modificar el usuario?",
                            "Confirmar modificación",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question
                        );

                        if (confirmacion != DialogResult.Yes)
                        {
                            return;
                        }
                        // Si el usuario confirma, se actualiza normalmente
                        usuario.nombre = datos.nombre;
                        usuario.email = datos.email;
                        usuario.contraseña = datos.contraseña;
                        usuario.rol = datos.rol;
                        usuario.permisos = datos.permisos;

                        db.Update(usuario);
                        MessageBox.Show("Datos guardados exitosamente",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    Limpiar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar usuario: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(listTextBox[0].Text))
            {
                MessageBox.Show("El nombre es requerido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                listTextBox[0].Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(listTextBox[1].Text))
            {
                MessageBox.Show("El email es requerido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                listTextBox[1].Focus();
                return false;
            }

            if (!textBoxEvent.comprobarFormatoEmail(listTextBox[1].Text))
            {
                MessageBox.Show("Formato de email inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                listTextBox[1].Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(listTextBox[2].Text))
            {
                MessageBox.Show("La contraseña es requerida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                listTextBox[2].Focus();
                return false;
            }

            if (!listRadio.Any(r => r.Checked))
            {
                MessageBox.Show("Debe seleccionar un rol", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private (string nombre, string email, string rol, string permisos, string contraseña) ObtenerDatosFormulario()
        {
            string rol = listRadio.FirstOrDefault(r => r.Checked)?.Text ?? "";
            string permisos;

            int seleccionados = listCheckBox.Count(c => c.Checked);
            if (seleccionados == listCheckBox.Count)
                permisos = "Todos";
            else if (seleccionados == 0)
                permisos = "Sin permisos";
            else
                permisos = string.Join(",", listCheckBox.Where(c => c.Checked).Select(c => c.Text));

            return (
                listTextBox[0].Text.Trim(),
                listTextBox[1].Text.Trim(),
                rol,
                permisos,
                listTextBox[2].Text.Trim()
            );
        }

        #endregion

        #region BÚSQUEDA Y CARGA

        private void Buscar(string campo)
        {
            try
            {
                using (var db = new Conexion())
                {
                    var usuarios = string.IsNullOrEmpty(campo)
                        ? db._Usuario.ToList()
                        : db._Usuario.Where(u =>
                            u.nombre.Contains(campo) ||
                            u.email.Contains(campo) ||
                            u.rol.Contains(campo) ||
                            u.permisos.Contains(campo)).ToList();

                    var resultado = usuarios.Select(u => new
                    {
                        IDUsuario = u.idusuario,
                        Nombre = u.nombre,
                        Email = u.email,
                        Rol = u.rol,
                        Permisos = u.permisos,
                        Contraseña = "••••••••",
                        FechaRegistro = u.FechaRegistro.ToString("dd/MM/yyyy")
                    }).ToList();

                    dataGridView.DataSource = resultado;
                    listLabel[4].Text = $"Total de usuarios: {resultado.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar usuarios: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BuscarPorId()
        {
            if (!int.TryParse(txtBuscarId.Text, out int id))
            {
                MessageBox.Show("Ingrese un ID numérico válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var db = new Conexion())
                {
                    var usuario = db._Usuario.FirstOrDefault(u => u.idusuario == id);
                    if (usuario == null)
                    {
                        MessageBox.Show("Usuario no encontrado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    CargarUsuarioEnFormulario(usuario);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar usuario: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarUsuarioEnFormulario(Usuarios usuario)
        {
            idUsuarioActual = usuario.idusuario;
            accion = "update";

            listTextBox[0].Text = usuario.nombre;
            listTextBox[1].Text = usuario.email;
            listTextBox[2].Text = usuario.contraseña;

            foreach (var radio in listRadio)
                radio.Checked = radio.Text.Equals(usuario.rol, StringComparison.OrdinalIgnoreCase);

            var permisos = usuario.permisos.Split(',').Select(p => p.Trim()).ToList();
            foreach (var check in listCheckBox)
                check.Checked = usuario.permisos == "Todos" || permisos.Contains(check.Text);

            if (btnRegistrar != null)
            {
                btnRegistrar.Text = "Modificar";
                btnRegistrar.BackColor = Color.Orange;
            }
        }

        #endregion

        #region ELIMINAR / LIMPIAR

        private void EliminarUsuario()
        {
            if (idUsuarioActual == 0)
            {
                MessageBox.Show("Seleccione un usuario antes de eliminar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Desea eliminar el usuario?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var db = new Conexion())
                    {
                        db._Usuario.Where(u => u.idusuario == idUsuarioActual).Delete();
                        MessageBox.Show("Datos eliminados exitosamente",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Limpiar();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void Limpiar()
        {
            accion = "insert";
            idUsuarioActual = 0;
            txtBuscarId.Text = "";

            foreach (var t in listTextBox) t.Text = "";
            foreach (var r in listRadio) r.Checked = false;
            foreach (var c in listCheckBox) c.Checked = false;

            if (btnRegistrar != null)
            {
                btnRegistrar.Text = "Registrar";
                btnRegistrar.BackColor = Color.DarkGreen;
            }

            Buscar(""); // refrescar la lista
        }

        #endregion

        #region ROLES

        public void RolSeleccionado(string rol)
        {
            foreach (var check in listCheckBox)
                check.Checked = false;

            switch (rol)
            {
                case "Gerente":
                    foreach (var check in listCheckBox)
                        check.Checked = true;
                    break;

                case "Almacenista":
                    foreach (var check in listCheckBox)
                        if (check.Text == "Categorías" || check.Text == "Gestion de Productos")
                            check.Checked = true;
                    break;

                case "Encargado de caja":
                    foreach (var check in listCheckBox)
                        if (check.Text == "Ventas" || check.Text == "Cotizaciones")
                            check.Checked = true;
                    break;
            }
        }

        public Usuarios buscarUsuarioPorEmail(String email) {
            using (var db = new Conexion()) {
                Usuarios usuario = db._Usuario.FirstOrDefault(u => u.email.Equals(email));
                return usuario;
            }
        }

        #endregion
    }
}
