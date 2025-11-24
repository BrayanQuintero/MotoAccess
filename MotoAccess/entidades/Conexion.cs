using LinqToDB;
using LinqToDB.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MotoAccess.entidades
{
    public class Conexion : DataConnection
    {
        public Conexion() : base("Laura") { }

        public ITable<Usuarios> _Usuario { get { return this.GetTable<Usuarios>(); } }
        public ITable<Categorias> _Categoria { get { return this.GetTable<Categorias>(); } }
        public ITable<Productos> _Productos { get { return this.GetTable<Productos>(); } }


        public ITable<Ventas> _Ventas { get { return this.GetTable<Ventas>(); } }

        public ITable<Cotizaciones> _Cotizaciones { get { return this.GetTable<Cotizaciones>(); } }

        public ITable<DetallesVentas> _DetallesVentas { get { return this.GetTable<DetallesVentas>(); } }

        public ITable<DetallesCotizacion> _DetallesCotizacion { get { return this.GetTable<DetallesCotizacion>(); } }
    }
}
