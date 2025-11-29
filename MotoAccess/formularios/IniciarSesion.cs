using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MotoAccess;
using MotoAccess.clases;
using MotoAccess.entidades;
//using Logica;

namespace Formulario1
{
    public partial class frmLogin : Form
    {
        clsUsuarios usuariosManager;
        List<TextBox> listTextBox;
        private TextBoxEvent textBoxEvent;
        private Usuarios usuario;
        public frmLogin()
        {
            InitializeComponent();
            usuariosManager = new clsUsuarios();
            textBoxEvent = new TextBoxEvent();
            listTextBox = new List<TextBox>();
            listTextBox.Add(txtEmail);
            listTextBox.Add(txtContraseña);
            object[] imagenes = { pbxLogo };
            txtContraseña.Font = new Font("Microsoft Sans Serif", 16);
            txtEmail.Font = new Font("Microsoft Sans Serif", 16);

        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {
            if (txtContraseña.Text.Equals("Contraseña") || txtContraseña.Text.Equals(string.Empty))
            {
                txtContraseña.ForeColor = Color.Gray;
                lineaContra.BackColor = Color.Black;
            } else
            {
                txtContraseña.ForeColor = Color.DarkGreen;
                lineaContra.BackColor = Color.DarkGreen;
            }
            //if (txtContraseña.Text.Equals("Contraseña") || txtContraseña.Text.Equals(string.Empty))
            //{
            //    txtContraseña.ForeColor = Color.Gray;
            //    lineaContra.BackColor = Color.Black;
            //} 
            //else if (txtContraseña.Text.Equals("La contraseña es requerida") || txtContraseña.Text.Equals("Contraseña incorrecta")) {
            //    lineaContra.BackColor = Color.Red;
            //    txtContraseña.ForeColor = Color.Red;
            //}
            //else
            //{
            //    txtContraseña.ForeColor = Color.DarkGreen;
            //    lineaContra.BackColor = Color.DarkGreen;
            //}

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            if (txtEmail.Text.Equals("Email") || txtEmail.Text.Equals(string.Empty))
            {
                txtEmail.ForeColor = Color.Gray;
                lineaEmail.BackColor = Color.Black;

            }
            else 
            { 
                txtEmail.ForeColor = Color.DarkGreen;
                txtEmail.Font = new Font("Microsoft Sans Serif", 16);
                lineaEmail.BackColor = Color.DarkGreen;            
            }
        }

        private void lblSalir_MouseClick(object sender, MouseEventArgs e)
        {
            this.Close();
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmail.Text))
            {
                txtEmail.Text = "Email";
                txtEmail.ForeColor = Color.Gray;
            }
        }

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            txtEmail.SelectionStart = txtEmail.Text.Length;
            txtEmail.SelectionLength = 0;
            if (txtEmail.Text.Equals("Email") || txtEmail.Text.Equals("El email no es valido") || txtEmail.Text.Equals("Correo no encontrado"))
            {
                txtEmail.Text = "";
            }
        }

        private void frmLogin_Activated(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void txtContraseña_Enter(object sender, EventArgs e)
        {
            txtContraseña.SelectionStart = txtContraseña.Text.Length;
            txtContraseña.SelectionLength = 0;
            if (txtContraseña.Text.Equals("Contraseña") || txtContraseña.Text.Equals("La contraseña es requerida") 
                                                    || txtContraseña.Text.Equals("Contraseña incorrecta")) {
                txtContraseña.Text = "";
                txtContraseña.UseSystemPasswordChar = true;
            }
        }

        private void txtContraseña_Leave(object sender, EventArgs e)
        {
            if (txtContraseña.Text.Equals(""))
            {
                txtContraseña.UseSystemPasswordChar = false;
                txtContraseña.Text = "Contraseña";
                txtContraseña.ForeColor = Color.Gray;
                lineaContra.ForeColor = Color.Black;
            }
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (iniciarSesion(txtEmail.Text, txtContraseña.Text)) {
                Sesion.usuarioActual = usuario;
                MessageBox.Show($"Bienvenido {usuario.nombre}", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmMenuPrincipal menuPrincipal = new frmMenuPrincipal();
                menuPrincipal.Show();
                this.Hide();
            }

        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private bool iniciarSesion(String email, String contraseña) {
            if (string.IsNullOrWhiteSpace(contraseña) || contraseña == "Contraseña")
            {
                MessageBox.Show("La contraseña es requerida", "Advertencia",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            usuario = usuariosManager.buscarUsuarioPorEmail(email);

            if (usuario == null) {
                MessageBox.Show("Email incorrecto","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lineaEmail.BackColor = Color.Red;
                txtEmail.ForeColor = Color.Red;
                return false;
            }

            if (contraseña.Equals(usuario.contraseña)) {
                return true;
            }
            MessageBox.Show("Contraseña incorrecta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lineaContra.BackColor = Color.Red;
            txtContraseña.ForeColor = Color.Red;
            return false;

        }

    }
}
