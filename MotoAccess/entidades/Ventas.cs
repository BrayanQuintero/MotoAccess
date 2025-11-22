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
        public int idventa { set; get; }
        public int idcotizacion { set; get; }
        [Nullable]
        public decimal total { set; get; }
        public DateTime Fecha { set; get; }
        

    } 
}
