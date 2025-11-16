using LinqToDB;
using MotoAccess.entidades;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MotoAccess.clases
{
    public class clsUsuarios
    {// ===============================
        //       BÚSQUEDA
        // ===============================

        public Usuarios buscar(int idUsuario)
        {
            using (var db = new Conexion())
            {
                return db._Usuario
                    .FirstOrDefault(u => u.idusuario == idUsuario);
            }
        }

        public List<Usuarios> buscar()
        {
            using (var db = new Conexion())
            {
                return db._Usuario.ToList();
            }
        }

        public Usuarios buscarUsuarioPorEmail(string email)
        {
            using (var db = new Conexion())
            {
                return db._Usuario
                    .FirstOrDefault(u => u.email == email);
            }
        }

        // ===============================
        //       REGISTRAR
        // ===============================

        public bool registrar(Usuarios usuario)
        {
            using (var db = new Conexion())
            {
                var emailExiste = db._Usuario.Any(u => u.email == usuario.email);
                if (emailExiste) return false;

                // SQL genera el ID automáticamente
                db.Insert(usuario);
            }

            return true;
        }

        // ===============================
        //       MODIFICAR
        // ===============================

        public bool modificar(Usuarios usuario)
        { // ❗ Aquí sí debe existir el usuario
            var usuarioExistente = buscar(usuario.idusuario);
            if (usuarioExistente == null)
                return false;

            using (var db = new Conexion())
            {
                // 🔧 CORRECCIÓN: Mantener la fecha original del usuario
                usuario.FechaRegistro = usuarioExistente.FechaRegistro;

                db.Update(usuario);
            }
            return true;
        }

        // ===============================
        //         ELIMINAR
        // ===============================

        public bool eliminar(int idUsuario)
        {
            using (var db = new Conexion())
            {
                var usuario = db._Usuario
                    .FirstOrDefault(u => u.idusuario == idUsuario);

                if (usuario == null) return false;

                db.Delete(usuario);
            }
            return true;
        }
    }
}
