using LinqToDB.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoAccess.entidades
{
    public class Ventas
    {
        [PrimaryKey, Identity]
        public int IDVenta { set; get; }
        public int IDCotizacion { set; get; }
        [Nullable]
        public decimal Total { set; get; }
        public DateTime Fecha { set; get; }
        

    } 
}
