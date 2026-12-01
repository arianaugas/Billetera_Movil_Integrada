using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Desafio_Estructura
{
    // Seguridad estándar autorizada; no sustituye las estructuras académicas.
    internal static class PasswordHasher
    {
        internal static (string Hash, string Salt) Crear(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 210000, HashAlgorithmName.SHA256, 32);
            return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
        }
        internal static bool Verificar(string password, string hash, string salt)
        {
            byte[] esperado = Convert.FromBase64String(hash);
            byte[] calculado = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(salt),
                210000, HashAlgorithmName.SHA256, esperado.Length);
            return CryptographicOperations.FixedTimeEquals(esperado, calculado);
        }
    }

    public sealed class ServicioUsuarios
    {
        private readonly ListaEnlazada<Usuario> usuarios = new ListaEnlazada<Usuario>();
        private readonly ListaEnlazada<SesionUsuario> sesiones = new ListaEnlazada<SesionUsuario>();
        private int ultimoId;

        public ServicioUsuarios()
        {
            // Cuentas ficticias de demostración, reiniciadas con la aplicación en memoria.
            CrearInterno("Administrador", "admin", "Admin123*", RolUsuario.Administrador);
            CrearInterno("Ventas", "ventas", "Ventas123*", RolUsuario.Ventas);
            CrearInterno("Almacén", "almacen", "Almacen123*", RolUsuario.Almacen);
        }

        public SesionUsuario? Autenticar(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password)) return null;
            if (!usuarios.Buscar(u => string.Equals(u.Login, login.Trim(), StringComparison.OrdinalIgnoreCase),
                out Usuario usuario) || !usuario.Activo || !PasswordHasher.Verificar(password, usuario.Hash, usuario.Salt))
                return null;
            var sesion = new SesionUsuario(usuario);
            sesiones.AgregarAlFinal(sesion);
            return sesion;
        }

        public void Exigir(SesionUsuario sesion, params RolUsuario[] permitidos)
        {
            if (sesion == null || !sesion.Vigente || !sesion.Usuario.Activo ||
                !sesiones.Buscar(s => ReferenceEquals(s, sesion), out _))
                throw new InvalidOperationException("La sesión no es válida o la cuenta está desactivada.");
            foreach (RolUsuario rol in permitidos)
                if (sesion.Usuario.Rol == rol) return;
            throw new InvalidOperationException("No tienes permiso para esta operación.");
        }

        public void Cerrar(SesionUsuario sesion)
        {
            if (sesion != null) sesion.Vigente = false;
        }

        public IEnumerable<Usuario> Listar(SesionUsuario sesion)
        { Exigir(sesion, RolUsuario.Administrador); return usuarios.Recorrer(); }

        public void Crear(SesionUsuario sesion, string nombre, string login, string password, RolUsuario rol)
        { Exigir(sesion, RolUsuario.Administrador); CrearInterno(nombre, login, password, rol); }

        private void CrearInterno(string nombre, string login, string password, RolUsuario rol)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password) || password.Length < 8 || !Enum.IsDefined(rol))
                throw new ArgumentException("Nombre, usuario y contraseña de al menos 8 caracteres son obligatorios.");
            if (usuarios.Buscar(u => string.Equals(u.Login, login.Trim(), StringComparison.OrdinalIgnoreCase), out _))
                throw new ArgumentException("El nombre de usuario ya existe.");
            var seguridad = PasswordHasher.Crear(password);
            var nuevo = new Usuario(checked(ultimoId + 1), nombre.Trim(), login.Trim(), rol, seguridad.Hash, seguridad.Salt);
            usuarios.AgregarAlFinal(nuevo);
            ultimoId = nuevo.Id;
        }

        public void CambiarActivo(SesionUsuario sesion, int id, bool activo)
        {
            Exigir(sesion, RolUsuario.Administrador);
            if (!usuarios.Buscar(u => u.Id == id, out Usuario usuario)) throw new ArgumentException("Usuario inexistente.");
            if (!activo && usuario.Id == sesion.Usuario.Id) throw new InvalidOperationException("No puedes desactivar tu propia cuenta.");
            if (!activo && usuario.Rol == RolUsuario.Administrador)
            {
                int administradores = 0;
                foreach (Usuario u in usuarios.Recorrer())
                    if (u.Activo && u.Rol == RolUsuario.Administrador) administradores++;
                if (administradores <= 1) throw new InvalidOperationException("No se puede desactivar al último administrador.");
            }
            usuario.Activo = activo;
        }
    }
}
