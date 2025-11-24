using LinqToDB.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoAccess.entidades
{
    public class DetallesVentas
    {
        [PrimaryKey(1)]
        public int IDVenta { get; set; }
        [PrimaryKey(2)]
        public int IDProducto { get; set; }   
        public int Cantidad { get; set; }
    }
}
