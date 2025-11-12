using InterfazProductos;
using LinqToDB;
using MotoAccess.entidades;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MotoAccess.clases
{
    public class clsCategorias
    {
        private List<TextBox> listTextBox;
        private List<Label> listLabel;
        private DataGridView dataGridView;
        private TextBox txtBuscarId;
        private Button btnRegistrar;

        private int idCategoriaActual = 0;

        public clsCategorias(List<TextBox> listTextBox, List<Label> listLabel,
            DataGridView dataGridView, TextBox txtBuscarId, Button btnRegistrar)
        {
            this.listTextBox = listTextBox;
            this.listLabel = listLabel;
            this.dataGridView = dataGridView;
            this.txtBuscarId = txtBuscarId;
            this.btnRegistrar = btnRegistrar;

            dataGridView.AutoGenerateColumns = false;
            Buscar(""); // Cargar datos al iniciar
        }
        public clsCategorias() { }

        public void Accion(string tipo)
        {
            switch (tipo.ToLower())
            {
                case "registrar":
                    RegistrarOActualizar();
                    break;
                case "modificar":
                    RegistrarOActualizar(true);
                    break;
                case "eliminar":
                    EliminarCategoria();
                    break;
                case "buscar":
                    BuscarPorId();
                    break;
                case "limpiar":
                    Limpiar();
                    break;
            }
        }

        private void RegistrarOActualizar(bool modificar = false)
        {
            if (string.IsNullOrWhiteSpace(listTextBox[0].Text))
            {
                MessageBox.Show("Debe ingresar un nombre de categoría.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new Conexion())
                {
                    var nombre = listTextBox[0].Text.Trim();

                    // Validar duplicados
                    var existente = db._Categoria
                        .FirstOrDefault(c => c.Nombre == nombre && c.IDCategoria != idCategoriaActual);

                    if (existente != null)
                    {
                        MessageBox.Show("Ya existe una categoría con ese nombre.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!modificar)
                    {
                        // Registrar directamente
                        db.Insert(new Categorias
                        {
                            Nombre = nombre,
                            FechaRegistro = DateTime.Now
                        });

                        MessageBox.Show("Categoría registrada.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        var categoria = db._Categoria.FirstOrDefault(c => c.IDCategoria == idCategoriaActual);
                        if (categoria == null)
                        {
                            MessageBox.Show("No se encontró la categoría para modificar.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Si no hay cambios, limpiar y salir
                        if (categoria.Nombre == nombre)
                        {
                            Limpiar();
                            return;
                        }

                        // Confirmar antes de modificar
                        if (MessageBox.Show("¿Desea modificar esta categoría?", "Confirmar modificación",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                            return;

                        categoria.Nombre = nombre;
                        db.Update(categoria);

                        MessageBox.Show("Datos modificados exitosamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    Limpiar();
                    Buscar("");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar categoría: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void EliminarCategoria()
        {
            if (idCategoriaActual == 0)
            {
                MessageBox.Show("Seleccione o busque una categoría antes de eliminar.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Desea eliminar esta categoría?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var db = new Conexion())
                {
                    db._Categoria.Where(c => c.IDCategoria == idCategoriaActual).Delete();
                }

                MessageBox.Show("Datos eliminados exitosamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                Buscar("");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Buscar(string filtro)
        {
            try
            {
                using (var db = new Conexion())
                {
                    var lista = db._Categoria
                        .Where(c => c.Nombre.Contains(filtro) || filtro == "")
                        .Select(c => new { c.IDCategoria, c.Nombre, c.FechaRegistro })
                        .ToList();

                    dataGridView.DataSource = lista;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BuscarPorId()
        {
            if (!int.TryParse(txtBuscarId.Text, out int id))
            {
                MessageBox.Show("Ingrese un ID válido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var db = new Conexion())
                {
                    var categoria = db._Categoria.FirstOrDefault(c => c.IDCategoria == id);

                    if (categoria == null)
                    {
                        MessageBox.Show("Categoría inexistente.", "Información",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    idCategoriaActual = categoria.IDCategoria;
                    listTextBox[0].Text = categoria.Nombre;
                    btnRegistrar.Text = "Modificar";
                    btnRegistrar.BackColor = Color.Orange;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar por ID: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Limpiar()
        {
            idCategoriaActual = 0;
            foreach (var t in listTextBox) t.Clear();
            foreach (var l in listLabel) l.ForeColor = Color.Black;

            txtBuscarId.Clear();
            btnRegistrar.Text = "Registrar";
            btnRegistrar.BackColor = Color.DarkGreen;
        }

        public List<Categorias> buscar()
        {
            List<Categorias> categorias = new List<Categorias>();
            using (var db = new Conexion())
            {
                categorias = db._Categoria.ToList();
            }
            return categorias;
        }
    }
}

