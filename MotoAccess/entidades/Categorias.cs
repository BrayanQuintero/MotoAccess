using LinqToDB.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace MotoAccess.entidades
{
    public class Categorias
    {
        [PrimaryKey, Identity]
        public int IDCategoria { set; get; }
        public string Nombre { set; get; }
        public DateTime FechaRegistro { set; get; }

        public override string ToString()
        {
            return Nombre; 
        }
    }
}
