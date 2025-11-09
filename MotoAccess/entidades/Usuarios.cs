using LinqToDB.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoAccess.entidades
{
    public class Usuarios
    {
        [PrimaryKey, Identity]
        public int idusuario { set; get; }
        public string nombre { set; get; }
        public string email { set; get; }
        public string contraseña { set; get; }
        public string rol { set; get; }
        public string permisos { set; get; }
        public DateTime FechaRegistro { set; get; }
    }
}
