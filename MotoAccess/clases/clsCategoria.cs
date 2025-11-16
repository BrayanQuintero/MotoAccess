using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MotoAccess.entidades;

namespace MotoAccess.clases
{
    internal class clsCategoria
    {
        private TextBoxEvent textBoxEvent;
        private List<TextBox> listTextBox;
        private List<Label> listLabel;
        private DataGridView dataGridView;
        private TextBox txtBuscarId;
        private Button btnRegistrar;

        private string accion = "insert";
        private int idCategoriaActual = 0;

        public clsCategoria() { }
        public clsCategoria(List<TextBox> listTextBox, List<Label> listLabel,
            DataGridView dataGridView, TextBox txtBuscarId, Button btnRegistrar)
        {
            textBoxEvent = new TextBoxEvent();
            this.listTextBox = listTextBox; 
            this.listLabel = listLabel;
            this.dataGridView = dataGridView;
            this.txtBuscarId= txtBuscarId;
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

        private void RegistrarOActualizar()
        {
            if (!ValidarFormulario()) return;

            try
            {
                using (var db = new Conexion())
                {
                    var datos = ObtenerDatosFormulario();

                    // Verificar si el categoria ya existe
                    var CategoriaExistente = db._Categoria.FirstOrDefault(u => u.nombre == datos.nombre);

                    if (CategoriaExistente != null && CategoriaExistente.IDCategoria != idCategoriaActual)
                    {
                        MessageBox.Show("La categoria ya existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        listTextBox[1].Focus();
                        return;
                    }

                    if (accion == "insert")
                    {
                        db.Insert(new Categoria
                        {
                            Nombre = datos.Nombre,
                            
                            FechaRegistro = DateTime.Now
                        });

                        MessageBox.Show("Usuario registrado correctamente",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else // UPDATE
                    {
                        var categoria= db._.FirstOrDefault(u => u.IDCategoria == idCategoriaActual);
                        if (categoria == null)
                        {
                            MessageBox.Show("Usuario no encontrado para actualizar",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Comparar si no hubo ningún cambio
                        bool sinCambios =
                            categoria.Nombre == datos.Nombre;
                            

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
                        categoria.Nombre = datos.Nombre;
                        

                        db.Update(categoria);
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


        }
}
