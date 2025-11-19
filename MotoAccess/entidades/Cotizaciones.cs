using LinqToDB.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoAccess.entidades
{
    public class Cotizaciones
    {
        [PrimaryKey, Identity]
        public int idcotizacion { set; get; }
        public decimal total { set; get; }
        public DateTime Fecha { set; get; }

        public string estado { set; get; }
    }
}
