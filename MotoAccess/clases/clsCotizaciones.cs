using LinqToDB;
using MotoAccess.entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoAccess.clases
{
    public class clsCotizaciones
    {
     /*   public Cotizaciones buscar(int IDCotizacion)
        {
            Cotizaciones cotizacion = new Cotizaciones();
            using (var db = new Conexion())
            {
                cotizacion = db._Cotizaciones
                    .LoadWith(c => c.DetallesCotizacion)
                    .FirstOrDefault(c => c.IDCotizacion == IDCotizacion);
            }
            return cotizacion;
        }

        public List<Cotizaciones> buscar()
        {
            List<Cotizaciones> cotizaciones = new List<Cotizaciones>();
            using (var db = new Conexion())
            {
                cotizaciones = db._Cotizaciones
                    .LoadWith(c => c.DetallesCotizacion)
                    .ToList();
            }
            return cotizaciones;
        }

        public bool registrar(Cotizaciones cotizacion, List<DetallesCotizacion> detalles)
        {
            using (var db = new Conexion())
            {
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // 1. INSERTAR COTIZACIÓN
                        cotizacion.idcotizacion = db.InsertWithInt32Identity(cotizacion);

                        // 2. INSERTAR DETALLES (SOLO VERIFICAR STOCK, NO MODIFICAR)
                        foreach (var detalle in detalles)
                        {
                            detalle.idcotizacion = cotizacion.idcotizacion;

                            // VERIFICAR STOCK DISPONIBLE
                            var producto = db._Productos.FirstOrDefault(p => p.IDProducto == detalle.IDProducto);
                            if (producto != null && producto.Stock < detalle.cantidad)
                            {
                                transaction.Rollback();
                                return false; // Stock insuficiente
                            }

                            db.Insert(detalle);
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

        public bool modificar(Cotizaciones cotizacion, List<DetallesCotizacion> nuevosDetalles)
        {
            using (var db = new Conexion())
            {
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // 1. OBTENER COTIZACIÓN EXISTENTE
                        var cotizacionExistente = db._Cotizaciones.FirstOrDefault(c => c.idcotizacion == cotizacion.idcotizacion);
                        if (cotizacionExistente == null)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        // 2. ELIMINAR DETALLES EXISTENTES
                        db._DetallesCotizacion
                            .Where(d => d.idcotizacion == cotizacion.idcotizacion)
                            .Delete();

                        // 3. ACTUALIZAR COTIZACIÓN
                        cotizacion.Fecha = cotizacionExistente.Fecha; // Mantener fecha original
                        db.Update(cotizacion);

                        // 4. INSERTAR NUEVOS DETALLES (VERIFICAR STOCK)
                        foreach (var detalle in nuevosDetalles)
                        {
                            detalle.idcotizacion = cotizacion.idcotizacion;

                            // VERIFICAR STOCK DISPONIBLE
                            var producto = db._Productos.FirstOrDefault(p => p.IDProducto == detalle.IDProducto);
                            if (producto != null && producto.Stock < detalle.cantidad)
                            {
                                transaction.Rollback();
                                return false; // Stock insuficiente
                            }

                            db.Insert(detalle);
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

        public bool eliminar(int IDCotizacion)
        {
            using (var db = new Conexion())
            {
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // 1. ELIMINAR DETALLES (CASCADE)
                        db._DetallesCotizacion
                            .Where(d => d.idcotizacion == IDCotizacion)
                            .Delete();

                        // 2. ELIMINAR COTIZACIÓN
                        var cotizacion = db._Cotizaciones.FirstOrDefault(c => c.idcotizacion == IDCotizacion);
                        if (cotizacion != null)
                        {
                            db.Delete(cotizacion);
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

        // MÉTODO PARA OBTENER DETALLES DE UNA COTIZACIÓN
        public List<DetallesCotizacion> obtenerDetalles(int IDCotizacion)
        {
            List<DetallesCotizacion> detalles = new List<DetallesCotizacion>();
            using (var db = new Conexion())
            {
                detalles = db._DetallesCotizacion
                    .LoadWith(d => d.idproducto)
                    .Where(d => d.idcotizacion == IDCotizacion)
                    .ToList();
            }
            return detalles;
        }

        // MÉTODO PARA CONVERTIR COTIZACIÓN EN VENTA (Y ELIMINAR COTIZACIÓN)
        public bool convertirEnVenta(int IDCotizacion)
        {
            using (var db = new Conexion())
            {
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // 1. OBTENER COTIZACIÓN Y SUS DETALLES
                        var cotizacion = db._Cotizaciones.FirstOrDefault(c => c.idcotizacion == IDCotizacion);
                        var detalles = db._DetallesCotizacion
                            .Where(d => d.idcotizacion == IDCotizacion)
                            .ToList();

                        if (cotizacion == null || detalles.Count == 0)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        // 2. CREAR VENTA
                        var venta = new Ventas
                        {
                            idcotizacion = IDCotizacion,
                            total = cotizacion.total ?? 0,
                            Fecha = DateTime.Now
                        };

                        // 3. CONVERTIR DETALLES DE COTIZACIÓN A DETALLES DE VENTA
                        var detallesVenta = detalles.Select(d => new DetallesVentas
                        {
                            idproducto = d.idproducto,
                            cantidad = d.cantidad
                        }).ToList();

                        // 4. REGISTRAR VENTA
                        venta.idventa = db.InsertWithInt32Identity(venta);

                        foreach (var detalle in detallesVenta)
                        {
                            detalle.idventa = venta.idventa;
                            db.Insert(detalle);

                            // ACTUALIZAR STOCK DEL PRODUCTO
                            var producto = db._Productos.FirstOrDefault(p => p.IDProducto == detalle.idproducto);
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

                        // 5. ELIMINAR COTIZACIÓN Y SUS DETALLES
                        db._DetallesCotizacion
                            .Where(d => d.idcotizacion == IDCotizacion)
                            .Delete();

                        db._Cotizaciones
                            .Where(c => c.idcotizacion == IDCotizacion)
                            .Delete();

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
        } */
    }
}
