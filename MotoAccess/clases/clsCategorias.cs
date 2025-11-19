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
        // ================================
        //      BÚSQUEDAS
        // ================================

        public Categorias Buscar(int idCategoria)
        {
            using (var db = new Conexion())
            {
                return db._Categoria
                    .FirstOrDefault(c => c.IDCategoria == idCategoria);
            }
        }

        public List<Categorias> Buscar()
        {
            using (var db = new Conexion())
            {
                return db._Categoria.ToList();
            }
        }

        public List<Categorias> Buscar(string filtro)
        {
            using (var db = new Conexion())
            {
                return db._Categoria
                    .Where(c => c.Nombre.Contains(filtro))
                    .ToList();
            }
        }

        // ================================
        //       REGISTRAR
        // ================================

        public bool Registrar(Categorias categoria)
        {
            using (var db = new Conexion())
            {
                var existe = db._Categoria
                    .FirstOrDefault(c => c.Nombre == categoria.Nombre);

                if (existe != null)
                    return false;

                categoria.FechaRegistro = DateTime.Now;

                db.Insert(categoria);
                return true;
            }
        }

        // ================================
        //       MODIFICAR
        // ================================

        public bool Modificar(Categorias categoria)
        {
            using (var db = new Conexion())
            {
                var existente = db._Categoria
                    .FirstOrDefault(c => c.IDCategoria == categoria.IDCategoria);

                if (existente == null)
                    return false;

                // Mantener fecha original
                categoria.FechaRegistro = existente.FechaRegistro;

                // Validar duplicado (excepto ella misma)
                var duplicado = db._Categoria
                    .FirstOrDefault(c => c.Nombre == categoria.Nombre &&
                                    c.IDCategoria != categoria.IDCategoria);

                if (duplicado != null)
                    return false;

                db.Update(categoria);
                return true;
            }
        }

        // ================================
        //       ELIMINAR
        // ================================

        public bool Eliminar(int idCategoria)
        {
            using (var db = new Conexion())
            {
                var categoria = db._Categoria
                    .FirstOrDefault(c => c.IDCategoria == idCategoria);

                if (categoria == null)
                    return false;

                db.Delete(categoria);
                return true;
            }
        }
    }
}

