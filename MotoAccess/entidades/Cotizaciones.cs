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
        public int IDCotizacion { set; get; }
        public decimal Total { set; get; }
        public DateTime Fecha { set; get; }

        public string Estado { set; get; }
    }
}
