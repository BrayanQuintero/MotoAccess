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
        public Ventas Buscar(int IDVenta)
        {
            using (var db = new Conexion())
            {
                return db._Ventas
                    .FirstOrDefault(v => v.IDVenta == IDVenta);
            }
        }

        public List<Ventas> Buscar()
        {
            using (var db = new Conexion())
            {
                return db._Ventas.ToList();
            }
        }

        public bool Registrar(Ventas venta, List<DetallesVentas> detalles)
        {
            using (var db = new Conexion())
            {
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // 1. INSERTAR VENTA (corregido)
                        venta.IDVenta = Convert.ToInt32(db.InsertWithIdentity(venta));

                        // 2. INSERTAR DETALLES Y ACTUALIZAR STOCK
                        foreach (var detalle in detalles)
                        {
                            detalle.IDVenta = venta.IDVenta;

                            // VERIFICAR Y ACTUALIZAR STOCK DEL PRODUCTO
                            var producto = db._Productos.FirstOrDefault(p => p.IDProducto == detalle.IDProducto);
                            if (producto != null)
                            {
                                if (producto.Stock >= detalle.Cantidad)
                                {
                                    // ACTUALIZAR STOCK
                                    producto.Stock -= detalle.Cantidad;
                                    db.Update(producto);

                                    // INSERTAR DETALLE
                                    db.Insert(detalle);
                                }
                                else
                                {
                                    transaction.Rollback();
                                    return false; // Stock insuficiente
                                }
                            }
                            else
                            {
                                transaction.Rollback();
                                return false; // Producto no encontrado
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Error al registrar venta: {ex.Message}");
                        return false;
                    }
                }
            }
        }

        public bool Modificar(Ventas venta, List<DetallesVentas> nuevosDetalles)
        {
            using (var db = new Conexion())
            {
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // 1. OBTENER VENTA EXISTENTE
                        var ventaExistente = db._Ventas.FirstOrDefault(v => v.IDVenta == venta.IDVenta);
                        if (ventaExistente == null)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        // 2. OBTENER DETALLES ORIGINALES
                        var detallesOriginales = db._DetallesVentas
                            .Where(d => d.IDVenta == venta.IDVenta)
                            .ToList();

                        // 3. REVERTIR STOCK DE DETALLES ORIGINALES
                        foreach (var detalleOriginal in detallesOriginales)
                        {
                            var producto = db._Productos.FirstOrDefault(p => p.IDProducto == detalleOriginal.IDProducto);
                            if (producto != null)
                            {
                                producto.Stock += detalleOriginal.Cantidad;
                                db.Update(producto);
                            }
                        }

                        // 4. ELIMINAR DETALLES ORIGINALES
                        db._DetallesVentas
                            .Where(d => d.IDVenta == venta.IDVenta)
                            .Delete();

                        // 5. ACTUALIZAR VENTA (mantener fecha original)
                        venta.Fecha = ventaExistente.Fecha;
                        db.Update(venta);

                        // 6. INSERTAR NUEVOS DETALLES Y ACTUALIZAR STOCK
                        foreach (var detalle in nuevosDetalles)
                        {
                            detalle.IDVenta = venta.IDVenta;

                            // VERIFICAR Y ACTUALIZAR STOCK DEL PRODUCTO
                            var producto = db._Productos.FirstOrDefault(p => p.IDProducto == detalle.IDProducto);
                            if (producto != null)
                            {
                                if (producto.Stock >= detalle.Cantidad)
                                {
                                    // ACTUALIZAR STOCK
                                    producto.Stock -= detalle.Cantidad;
                                    db.Update(producto);

                                    // INSERTAR DETALLE
                                    db.Insert(detalle);
                                }
                                else
                                {
                                    transaction.Rollback();
                                    return false; // Stock insuficiente
                                }
                            }
                            else
                            {
                                transaction.Rollback();
                                return false; // Producto no encontrado
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Error al modificar venta: {ex.Message}");
                        return false;
                    }
                }
            }
        }

        // MÉTODO PARA OBTENER DETALLES DE UNA VENTA
        public List<DetallesVentas> ObtenerDetalles(int IDVenta)
        {
            using (var db = new Conexion())
            {
                return db._DetallesVentas
                    .Where(d => d.IDVenta == IDVenta)
                    .ToList();
            }
        }

        // MÉTODO PARA CONVERTIR COTIZACIÓN EN VENTA
        public bool ConvertirCotizacionEnVenta(int IDCotizacion)
        {
            using (var db = new Conexion())
            {
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        Console.WriteLine($"=== CONVIRTIENDO COTIZACIÓN {IDCotizacion} ===");

                        // 1. OBTENER COTIZACIÓN
                        var cotizacion = db._Cotizaciones.FirstOrDefault(c => c.IDCotizacion == IDCotizacion);
                        Console.WriteLine($"Cotización encontrada: {cotizacion != null}");

                        if (cotizacion == null)
                        {
                            Console.WriteLine("❌ Cotización no existe");
                            transaction.Rollback();
                            return false;
                        }

                        // 2. OBTENER DETALLES
                        var detallesCotizacion = db._DetallesCotizacion
                            .Where(d => d.IDCotizacion == IDCotizacion)
                            .ToList();
                        Console.WriteLine($"Detalles encontrados: {detallesCotizacion.Count}");

                        if (detallesCotizacion.Count == 0)
                        {
                            Console.WriteLine("❌ No hay detalles en la cotización");
                            transaction.Rollback();
                            return false;
                        }

                        // 3. CREAR VENTA
                        var venta = new Ventas
                        {
                            Total = cotizacion.Total,
                            Fecha = DateTime.Now,
                            IDCotizacion = IDCotizacion
                        };
                        Console.WriteLine($"Creando venta con total: {venta.Total}");

                        // 4. INSERTAR VENTA
                        venta.IDVenta = Convert.ToInt32(db.InsertWithIdentity(venta));
                        Console.WriteLine($"Venta creada ID: {venta.IDVenta}");

                        // 5. CONVERTIR DETALLES
                        foreach (var detalleCot in detallesCotizacion)
                        {
                            var detalleVenta = new DetallesVentas
                            {
                                IDVenta = venta.IDVenta,
                                IDProducto = detalleCot.IDProducto,
                                Cantidad = detalleCot.Cantidad
                            };

                            var producto = db._Productos.FirstOrDefault(p => p.IDProducto == detalleCot.IDProducto);
                            Console.WriteLine($"Producto {detalleCot.IDProducto} - Stock: {producto?.Stock}, Cantidad: {detalleCot.Cantidad}");

                            if (producto != null && producto.Stock >= detalleCot.Cantidad)
                            {
                                producto.Stock -= detalleCot.Cantidad;
                                db.Update(producto);
                                db.Insert(detalleVenta);
                                Console.WriteLine($"Detalle convertido");
                            }
                            else
                            {
                                Console.WriteLine($"❌ Stock insuficiente para producto {detalleCot.IDProducto}");
                                transaction.Rollback();
                                return false;
                            }
                        }

                        // 6. ELIMINAR DETALLES COTIZACIÓN
                        var detallesEliminados = db._DetallesCotizacion
                            .Where(d => d.IDCotizacion == IDCotizacion)
                            .Delete();
                        Console.WriteLine($"Detalles eliminados: {detallesEliminados}");

                        // 7. ELIMINAR COTIZACIÓN
                        var cotizacionEliminada = db._Cotizaciones
                            .Where(c => c.IDCotizacion == IDCotizacion)
                            .Delete();
                        Console.WriteLine($"Cotización eliminada: {cotizacionEliminada}");

                        transaction.Commit();
                        Console.WriteLine("CONVERSIÓN EXITOSA");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"ERROR: {ex.Message}");
                        Console.WriteLine($"StackTrace: {ex.StackTrace}");
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }
    }
}
