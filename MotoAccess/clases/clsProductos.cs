using System;
using System.Collections.Generic;
using System.Linq;
using LinqToDB;
using MotoAccess.entidades;

namespace MotoAccess.clases
{
    public class clsProductos
    {

        public Productos buscar(int IDProducto) {
            Productos producto = new Productos();

            using (var db = new Conexion()) {
                producto = db._Productos
                    .LoadWith(p => p.categoria)
                    .FirstOrDefault(p => p.IDProducto == IDProducto);
            }
            return producto;
        }

        public List<Productos> buscar() {
            List <Productos> productos = new List<Productos>();
            using (var db = new Conexion()) {
                productos = db._Productos.LoadWith(p => p.categoria)
                    .ToList();
            }
            return productos;
        }
        public bool registrar(Productos producto)  {
            if (buscar(producto.IDProducto) != null) { return false; }

            using (var db = new Conexion()) {
                db.Insert(producto);
            }
            return true;
        }
        public bool modificar(Productos producto) {

            if (buscar(producto.IDProducto) == null)
            {
                return false;
            }

            using (var db = new Conexion())
            {
                // 🔧 CORRECCIÓN: Mantener la fecha original del producto
                var productoExistente = db._Productos
                    .FirstOrDefault(p => p.IDProducto == producto.IDProducto);

                if (productoExistente != null)
                {
                    producto.FechaRegistro = productoExistente.FechaRegistro;
                }

                db.Update(producto);
            }
            return true;
        }


        public bool eliminar(int IDProducto) {
            Productos producto = new Productos();

            using (var db = new Conexion()) {
                producto = db._Productos
                    .FirstOrDefault(p => p.IDProducto == IDProducto);               
                if (producto == null) { return false; }

                db.Delete(producto);
            }
            return true;
        }
    }
}
