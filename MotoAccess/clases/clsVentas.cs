using LinqToDB;
using MotoAccess.entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoAccess.clases
{
    public class clsVentas
    {
      /*  public Ventas buscar(int IDVenta)
        {
            Ventas venta = new Ventas();
            using (var db = new Conexion())
            {
                venta = db._Ventas
                    .LoadWith(v => v.DetallesVentas)
                    .FirstOrDefault(v => v.idventa == IDVenta);
            }
            return venta;
        }

        public List<Ventas> buscar()
        {
            List<Ventas> ventas = new List<Ventas>();
            using (var db = new Conexion())
            {
                ventas = db._Ventas
                    .LoadWith(v => v.DetallesVentas)
                    .ToList();
            }
            return ventas;
        }

        public bool registrar(Ventas venta, List<DetallesVentas> detalles)
        {
            using (var db = new Conexion())
            {
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // 1. INSERTAR VENTA
                        venta.idventa = db.InsertWithInt32Identity(venta);

                        // 2. INSERTAR DETALLES Y ACTUALIZAR STOCK
                        foreach (var detalle in detalles)
                        {
                            detalle.idventa = venta.idventa;
                            db.Insert(detalle);

                            // ACTUALIZAR STOCK DEL PRODUCTO
                            var producto = db._Productos.FirstOrDefault(p => p.IDProducto == detalle.IDProducto);
                            if (producto != null)
                            {
                                if (producto.Stock >= detalle.cantidad)
                                {
                                    producto.Stock -= detalle.cantidad;
                                    db.Update(producto);
                                }
                                else
                                {
                                    transaction.Rollback();
                                    return false; // Stock insuficiente
                                }
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        public bool modificar(Ventas venta, List<DetallesVentas> nuevosDetalles)
        {
            using (var db = new Conexion())
            {
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // 1. OBTENER VENTA EXISTENTE Y DETALLES ORIGINALES
                        var ventaExistente = db._Ventas.FirstOrDefault(v => v.idventa == venta.idventa);
                        if (ventaExistente == null)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        var detallesOriginales = db._DetallesVentas
                            .Where(d => d.idventa == venta.idventa)
                            .ToList();

                        // 2. REVERTIR STOCK DE DETALLES ORIGINALES
                        foreach (var detalleOriginal in detallesOriginales)
                        {
                            var producto = db._Productos.FirstOrDefault(p => p.IDProducto == detalleOriginal.IDProducto);
                            if (producto != null)
                            {
                                producto.Stock += detalleOriginal.cantidad;
                                db.Update(producto);
                            }
                        }

                        // 3. ELIMINAR DETALLES ORIGINALES
                        db._DetallesVentas
                            .Where(d => d.idventa == venta.idventa)
                            .Delete();

                        // 4. ACTUALIZAR VENTA
                        venta.Fecha = ventaExistente.Fecha; // Mantener fecha original
                        db.Update(venta);

                        // 5. INSERTAR NUEVOS DETALLES Y ACTUALIZAR STOCK
                        foreach (var detalle in nuevosDetalles)
                        {
                            detalle.idventa = venta.idventa;
                            db.Insert(detalle);

                            // ACTUALIZAR STOCK DEL PRODUCTO
                            var producto = db._Productos.FirstOrDefault(p => p.IDProducto == detalle.IDProducto);
                            if (producto != null)
                            {
                                if (producto.Stock >= detalle.cantidad)
                                {
                                    producto.Stock -= detalle.cantidad;
                                    db.Update(producto);
                                }
                                else
                                {
                                    transaction.Rollback();
                                    return false; // Stock insuficiente
                                }
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        // MÉTODO ELIMINAR REMOVIDO - LAS VENTAS NO SE ELIMINAN

        // MÉTODO PARA OBTENER DETALLES DE UNA VENTA
        public List<DetallesVentas> obtenerDetalles(int IDVenta)
        {
            List<DetallesVentas> detalles = new List<DetallesVentas>();
            using (var db = new Conexion())
            {
                detalles = db._DetallesVentas
                    .LoadWith(d => d.idproducto)
                    .Where(d => d.idventa == IDVenta)
                    .ToList();
            }
            return detalles;
        } */
    }
}
