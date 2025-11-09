using LinqToDB;
using LinqToDB.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoAccess.entidades
{
    public class Conexion : DataConnection
    {
        public Conexion() : base("Jesus") { }

        public ITable<Usuarios> _Usuario { get { return this.GetTable<Usuarios>(); } }
    }
}
