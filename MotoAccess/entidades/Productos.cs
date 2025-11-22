using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinqToDB.Mapping;

namespace MotoAccess.entidades
{
    public class Productos
    {
        [PrimaryKey]
        public int IDProducto { get; set; }
        public String Nombre { get; set; }
        [NotNull]
        public int IDCategoria { get; set; }
        public int Precio { get; set; }
        public int Stock { get; set; }
        public byte[] Foto { get; set; }
        public DateTime FechaRegistro { get; set; }

        [Association(ThisKey = "IDCategoria", OtherKey = "IDCategoria")]
        public Categorias categoria { get; set; }

    }
}
