using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Formulario1;
using InterfazCotizacion;
using InterfazProductos;
using InterfazVenta;
using MotoAccess.entidades;

namespace MotoAccess
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Usuarios usuarioTemp = new Usuarios();
            usuarioTemp.nombre = "Gerente";
            usuarioTemp.email = "gerente@gmail.com";
            usuarioTemp.contraseña = "1234";
            usuarioTemp.rol = "Gerente";
            Sesion.usuarioActual = usuarioTemp;

            Application.Run(new frmUsuarios());
            
        }
    }
}
