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
        public Cotizaciones Buscar(int IDCotizacion)
        {
            using (var db = new Conexion())
            {
                return db._Cotizaciones
                    .FirstOrDefault(c => c.IDCotizacion == IDCotizacion
                                      && c.Estado != "Pagada");
            }
        }

        public List<Cotizaciones> Buscar()
        {
            using (var db = new Conexion())
            {
                // Solo mostrar cotizaciones que NO estén "Pagadas"
                return db._Cotizaciones
                    .Where(c => c.Estado != "Pagada")
                    .ToList();
            }
        }

        public bool Registrar(Cotizaciones cotizacion, List<DetallesCotizacion> detalles)
        {
            using (var db = new Conexion())
            {
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // 1. INSERTAR COTIZACIÓN
                        cotizacion.IDCotizacion = Convert.ToInt32(db.InsertWithIdentity(cotizacion));

                        // 2. INSERTAR DETALLES SIN VERIFICAR STOCK
                        foreach (var detalle in detalles)
                        {
                            detalle.IDCotizacion = cotizacion.IDCotizacion;
                            db.Insert(detalle);

                            // ELIMINADO: Verificación de stock
                            // var producto = db._Productos.FirstOrDefault(p => p.IDProducto == detalle.IDProducto);
                            // if (producto != null && producto.Stock < detalle.Cantidad)
                            // {
                            //     transaction.Rollback();
                            //     return false; // Stock insuficiente
                            // }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Error al registrar cotización: {ex.Message}");
                        return false;
                    }
                }
            }
        }

        public bool Modificar(Cotizaciones cotizacion, List<DetallesCotizacion> nuevosDetalles)
        {
            using (var db = new Conexion())
            {
                using (var transaction = db.BeginTransaction())
                {
                    try
                    {
                        // 1. OBTENER COTIZACIÓN EXISTENTE
                        var cotizacionExistente = db._Cotizaciones
                            .FirstOrDefault(c => c.IDCotizacion == cotizacion.IDCotizacion);

                        if (cotizacionExistente == null)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        // 2. ELIMINAR DETALLES EXISTENTES
                        db._DetallesCotizacion
                            .Where(d => d.IDCotizacion == cotizacion.IDCotizacion)
                            .Delete();

                        // 3. ACTUALIZAR COTIZACIÓN (mantener fecha original)
                        cotizacion.Fecha = cotizacionExistente.Fecha;
                        db.Update(cotizacion);

                        // 4. INSERTAR NUEVOS DETALLES SIN VERIFICAR STOCK
                        foreach (var detalle in nuevosDetalles)
                        {
                            detalle.IDCotizacion = cotizacion.IDCotizacion;
                            db.Insert(detalle);

                            // ELIMINADO: Verificación de stock
                            // var producto = db._Productos.FirstOrDefault(p => p.IDProducto == detalle.IDProducto);
                            // if (producto != null && producto.Stock < detalle.Cantidad)
                            // {
                            //     transaction.Rollback();
                            //     return false; // Stock insuficiente
                            // }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Error al modificar cotización: {ex.Message}");
                        return false;
                    }
                }
            }
        }

        public bool Eliminar(int IDCotizacion)
        {
            using (var db = new Conexion())
            {
                try
                {
                    // 1. Eliminar detalles
                    var detallesEliminados = db._DetallesCotizacion
                        .Where(d => d.IDCotizacion == IDCotizacion)
                        .Delete();

                    // 2. Eliminar cotización y CAPTURAR resultado
                    var cotizacionesEliminadas = db._Cotizaciones
                        .Where(c => c.IDCotizacion == IDCotizacion)
                        .Delete();

                    // 3. Solo retornar true si realmente se eliminó AL MENOS UNA cotización
                    bool resultado = cotizacionesEliminadas > 0;

                    Console.WriteLine($"Eliminación - Detalles: {detallesEliminados}, Cotizaciones: {cotizacionesEliminadas}, Resultado: {resultado}");

                    return resultado;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al eliminar: {ex.Message}");
                    return false;
                }
            }
        }

        // MÉTODO PARA OBTENER DETALLES DE UNA COTIZACIÓN
        public List<DetallesCotizacion> ObtenerDetalles(int IDCotizacion)
        {
            using (var db = new Conexion())
            {
                return db._DetallesCotizacion
                    .Where(d => d.IDCotizacion == IDCotizacion)
                    .ToList();
            }
        }

        // MÉTODO PARA OBTENER COTIZACIÓN COMPLETA CON DETALLES
        public (Cotizaciones cotizacion, List<DetallesCotizacion> detalles) ObtenerCotizacionCompleta(int IDCotizacion)
        {
            using (var db = new Conexion())
            {
                var cotizacion = db._Cotizaciones.FirstOrDefault(c => c.IDCotizacion == IDCotizacion);
                var detalles = new List<DetallesCotizacion>();

                if (cotizacion != null)
                {
                    detalles = db._DetallesCotizacion
                        .Where(d => d.IDCotizacion == IDCotizacion)
                        .ToList();
                }

                return (cotizacion, detalles);
            }
        }
    }
}
