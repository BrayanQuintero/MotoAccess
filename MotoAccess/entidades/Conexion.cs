iusing LinqToDB;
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
        public Conexion() : base("Brayan") { }

        public ITable<Usuarios> _Usuario { get { return this.GetTable<Usuarios>(); } }
        public ITable<Categorias> _Categoria { get { return this.GetTable<Categorias>(); } }
        public ITable<Productos> _Productos { get { return this.GetTable<Productos>(); } }
    }
}
