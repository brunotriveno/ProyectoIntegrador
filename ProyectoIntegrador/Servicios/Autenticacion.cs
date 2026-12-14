using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using ProyectoIntegrador.Modelos;
using Microsoft.Win32;
using System.Text;

namespace ProyectoIntegrador.Servicios
{
    public class Autenticacion
    {
        private const int Iteraciones = 600000;

        private static readonly object bloqueo = new object();

        private static readonly string carpeta =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "HOMESAFE");

        private static readonly string archivo =
            Path.Combine(carpeta, "usuarios.json");

        public void RegistrarUsuarioAdicional(
    string usuarioActual,
    string contrasenaActual,
    string nuevoUsuario,
    string nuevaContrasena)
        {
            lock (bloqueo)
            {
                if (!ValidarUsuario(usuarioActual, contrasenaActual))
                {
                    throw new InvalidOperationException(
                        "La contraseña actual es incorrecta " +
                        "o la cuenta está bloqueada.");
                }

                List<Usuario> usuarios = CargarUsuarios();

                if (usuarios.Count >= 2)
                {
                    throw new InvalidOperationException(
                        "El sistema ya cuenta con dos administradores.");
                }

                Usuario nuevo = CrearUsuario(
                    nuevoUsuario, nuevaContrasena);

                bool existe = usuarios.Any(u =>
                    string.Equals(
                        u.NombreUsuario,
                        nuevo.NombreUsuario,
                        StringComparison.OrdinalIgnoreCase));

                if (existe)
                {
                    throw new ArgumentException(
                        "El nombre de usuario ya está registrado.");
                }

                usuarios.Add(nuevo);

                GuardarUsuarios(usuarios);
            }
        }
        public int ObtenerCantidadUsuarios()
        {
            lock (bloqueo)
            {
                return CargarUsuarios().Count;
            }
        }

        public bool ValidarUsuario(
            string nombreUsuario, string contrasena)
        {
            lock (bloqueo)
            {
                if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                    string.IsNullOrEmpty(contrasena) ||
                    contrasena.Length > 128)
                {
                    return false;
                }

                List<Usuario> usuarios = CargarUsuarios();

                Usuario? usuario = usuarios.FirstOrDefault(u =>
                    string.Equals(
                        u.NombreUsuario,
                        nombreUsuario.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (usuario == null)
                    return false;

                if (usuario.BloqueadoHasta.HasValue)
                {
                    if (usuario.BloqueadoHasta.Value > DateTime.UtcNow)
                        return false;

                    usuario.IntentosFallidos = 0;
                    usuario.BloqueadoHasta = null;
                }

                byte[] salt = Convert.FromBase64String(usuario.Salt);

                byte[] hashGuardado =
                    Convert.FromBase64String(usuario.Hash);

                byte[] hashIngresado = Rfc2898DeriveBytes.Pbkdf2(
                    contrasena,
                    salt,
                    usuario.Iteraciones,
                    HashAlgorithmName.SHA256,
                    32);

                bool valido = CryptographicOperations.FixedTimeEquals(
                    hashGuardado, hashIngresado);

                if (valido)
                {
                    usuario.IntentosFallidos = 0;
                    usuario.BloqueadoHasta = null;
                }
                else
                {
                    usuario.IntentosFallidos++;

                    if (usuario.IntentosFallidos >= 5)
                    {
                        usuario.BloqueadoHasta =
                            DateTime.UtcNow.AddSeconds(60);
                    }
                }

                GuardarUsuarios(usuarios);

                return valido;
            }
        }

        private const string rutaRegistro =
    @"Software\HOMESAFE";

        public int ObtenerSegundosBloqueo(string nombreUsuario)
        {
            lock (bloqueo)
            {
                List<Usuario> usuarios = CargarUsuarios();

                Usuario? usuario = usuarios.FirstOrDefault(u =>
                    string.Equals(
                        u.NombreUsuario,
                        nombreUsuario.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (usuario == null || !usuario.BloqueadoHasta.HasValue)
                    return 0;

                double segundos = (
                    usuario.BloqueadoHasta.Value - DateTime.UtcNow
                ).TotalSeconds;

                return Math.Max(0, (int)Math.Ceiling(segundos));
            }
        }

        private Usuario CrearUsuario(
    string nombreUsuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                nombreUsuario.Trim().Length < 3 ||
                nombreUsuario.Trim().Length > 30)
            {
                throw new ArgumentException(
                    "El usuario debe tener entre 3 y 30 caracteres.");
            }

            ValidarContrasenaSegura(nombreUsuario, contrasena);

            byte[] salt = RandomNumberGenerator.GetBytes(32);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                contrasena,
                salt,
                Iteraciones,
                HashAlgorithmName.SHA256,
                32);

            return new Usuario
            {
                NombreUsuario = nombreUsuario.Trim(),
                Hash = Convert.ToBase64String(hash),
                Salt = Convert.ToBase64String(salt),
                Iteraciones = Iteraciones,
                IntentosFallidos = 0,
                BloqueadoHasta = null
            };
        }
        public void EliminarUsuario(
    string nombreUsuario, string contrasena)
        {
            lock (bloqueo)
            {
                if (!ValidarUsuario(nombreUsuario, contrasena))
                {
                    throw new InvalidOperationException(
                        "La contraseña es incorrecta o la cuenta está bloqueada.");
                }

                List<Usuario> usuarios = CargarUsuarios();

                if (usuarios.Count <= 1)
                {
                    throw new InvalidOperationException(
                        "No puedes eliminar la última cuenta administrativa.");
                }

                int eliminados = usuarios.RemoveAll(u =>
                    string.Equals(
                        u.NombreUsuario,
                        nombreUsuario.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (eliminados != 1)
                {
                    throw new InvalidOperationException(
                        "No se pudo identificar la cuenta correctamente.");
                }

                GuardarUsuarios(usuarios);
            }
        }

        private string CrearCodigoRecuperacion(Usuario usuario)
        {
            string codigo = Convert.ToHexString(
                RandomNumberGenerator.GetBytes(16));

            usuario.HashRecuperacion = CalcularHashRecuperacion(codigo);
            usuario.IntentosRecuperacion = 0;
            usuario.RecuperacionBloqueadaHasta = null;

            return string.Join("-", Enumerable.Range(0, 8)
                .Select(i => codigo.Substring(i * 4, 4)));
        }

        private string CalcularHashRecuperacion(string codigo)
        {
            string normalizado = codigo
                .Replace("-", "")
                .Trim()
                .ToUpperInvariant();

            byte[] hash = SHA256.HashData(
                Encoding.UTF8.GetBytes(normalizado));

            return Convert.ToBase64String(hash);
        }
        public string GenerarCodigoRecuperacion(
    string nombreUsuario, string contrasena)
        {
            lock (bloqueo)
            {
                if (!ValidarUsuario(nombreUsuario, contrasena))
                {
                    throw new InvalidOperationException(
                        "Contraseña incorrecta o cuenta bloqueada.");
                }

                List<Usuario> usuarios = CargarUsuarios();

                Usuario usuario = usuarios.First(u =>
                    string.Equals(
                        u.NombreUsuario,
                        nombreUsuario.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                string codigo = CrearCodigoRecuperacion(usuario);

                GuardarUsuarios(usuarios);

                return codigo;
            }
        }
        public string RecuperarContrasena(
    string nombreUsuario,
    string codigo,
    string nuevaContrasena)
        {
            lock (bloqueo)
            {
                List<Usuario> usuarios = CargarUsuarios();

                Usuario? usuario = usuarios.FirstOrDefault(u =>
                    string.Equals(
                        u.NombreUsuario,
                        nombreUsuario.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (usuario == null ||
                    string.IsNullOrEmpty(usuario.HashRecuperacion))
                {
                    throw new InvalidOperationException(
                        "Usuario o código de recuperación incorrecto.");
                }

                if (usuario.RecuperacionBloqueadaHasta.HasValue)
                {
                    if (usuario.RecuperacionBloqueadaHasta.Value >
                        DateTime.UtcNow)
                    {
                        throw new InvalidOperationException(
                            "Recuperación bloqueada temporalmente.");
                    }

                    usuario.IntentosRecuperacion = 0;
                    usuario.RecuperacionBloqueadaHasta = null;
                }

                byte[] guardado = Convert.FromBase64String(
                    usuario.HashRecuperacion);

                byte[] ingresado = Convert.FromBase64String(
                    CalcularHashRecuperacion(codigo));

                if (!CryptographicOperations.FixedTimeEquals(
                    guardado, ingresado))
                {
                    usuario.IntentosRecuperacion++;

                    if (usuario.IntentosRecuperacion >= 5)
                    {
                        usuario.RecuperacionBloqueadaHasta =
                            DateTime.UtcNow.AddMinutes(5);
                    }

                    GuardarUsuarios(usuarios);

                    throw new InvalidOperationException(
                        "Código incorrecto o recuperación bloqueada.");
                }

                Usuario actualizado = CrearUsuario(
                    usuario.NombreUsuario,
                    nuevaContrasena);

                string nuevoCodigo =
                    CrearCodigoRecuperacion(actualizado);

                usuarios[usuarios.IndexOf(usuario)] = actualizado;

                GuardarUsuarios(usuarios);

                return nuevoCodigo;
            }
        }

        private List<Usuario> CargarUsuarios()
        {
            if (!SistemaConfigurado() || !File.Exists(archivo))
            {
                throw new InvalidOperationException(
                    "Las credenciales no están configuradas correctamente.");
            }

            string contenido = File.ReadAllText(archivo);

            byte[] datosProtegidos =
                Convert.FromBase64String(contenido);

            byte[] datos = DesprotegerDatos(datosProtegidos);

            string json = Encoding.UTF8.GetString(datos);

            List<Usuario>? usuarios =
                JsonSerializer.Deserialize<List<Usuario>>(json);

            if (usuarios == null || usuarios.Count == 0)
            {
                throw new InvalidOperationException(
                    "El archivo de credenciales no es válido.");
            }

            foreach (Usuario usuario in usuarios)
            {
                if (string.IsNullOrWhiteSpace(usuario.NombreUsuario) ||
                    usuario.Iteraciones != Iteraciones ||
                    Convert.FromBase64String(usuario.Hash).Length != 32 ||
                    Convert.FromBase64String(usuario.Salt).Length != 32)
                {
                    throw new InvalidOperationException(
                        "Las credenciales no son válidas.");
                }
            }

            return usuarios;
        }

        public void CambiarContrasena(
    string nombreUsuario,
    string contrasenaActual,
    string contrasenaNueva)
        {
            lock (bloqueo)
            {
                if (!ValidarUsuario(nombreUsuario, contrasenaActual))
                {
                    throw new InvalidOperationException(
                        "La contraseña actual es incorrecta " +
                        "o la cuenta está bloqueada.");
                }

                if (contrasenaActual == contrasenaNueva)
                {
                    throw new ArgumentException(
                        "La nueva contraseña debe ser diferente.");
                }

                List<Usuario> usuarios = CargarUsuarios();

                int indice = usuarios.FindIndex(u =>
                    string.Equals(
                        u.NombreUsuario,
                        nombreUsuario.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (indice < 0)
                {
                    throw new InvalidOperationException(
                        "No se encontró el usuario.");
                }

                Usuario anterior = usuarios[indice];

                Usuario actualizado = CrearUsuario(
                    anterior.NombreUsuario,
                    contrasenaNueva);

                actualizado.HashRecuperacion =
                    anterior.HashRecuperacion;

                actualizado.IntentosRecuperacion =
                    anterior.IntentosRecuperacion;

                actualizado.RecuperacionBloqueadaHasta =
                    anterior.RecuperacionBloqueadaHasta;

                usuarios[indice] = actualizado;

                GuardarUsuarios(usuarios);
            }
        }

        private void GuardarUsuarios(List<Usuario> usuarios)
        {
            Directory.CreateDirectory(carpeta);

            string json = JsonSerializer.Serialize(
                usuarios,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            byte[] datos = Encoding.UTF8.GetBytes(json);

            byte[] datosProtegidos = ProtegerDatos(datos);

            string temporal = archivo + ".tmp";

            File.WriteAllText(
                temporal,
                Convert.ToBase64String(datosProtegidos));

            File.Move(temporal, archivo, true);
        }

        private bool SistemaConfigurado()
        {
            using RegistryKey? clave =
                Registry.CurrentUser.OpenSubKey(rutaRegistro);

            return clave?.GetValue("Configurado") is int valor
                && valor == 1;
        }

        private void MarcarSistemaConfigurado()
        {
            using RegistryKey clave =
                Registry.CurrentUser.CreateSubKey(rutaRegistro);

            clave.SetValue(
                "Configurado",
                1,
                RegistryValueKind.DWord);
        }

        public bool ExisteConfiguracion()
        {
            bool configurado = SistemaConfigurado();
            bool existeArchivo = File.Exists(archivo);

            if (configurado != existeArchivo)
            {
                throw new InvalidOperationException(
                    "Se detectó una inconsistencia en las credenciales. " +
                    "Contacta con el responsable del sistema.");
            }

            return configurado && existeArchivo;
        }


        private byte[] ProtegerDatos(byte[] datos)
        {
            return ProtectedData.Protect(
                datos,
                null,
                DataProtectionScope.CurrentUser);
        }

        private byte[] DesprotegerDatos(byte[] datos)
        {
            return ProtectedData.Unprotect(
                datos,
                null,
                DataProtectionScope.CurrentUser);
        }

        public void RegistrarUsuarioInicial(
    string nombreUsuario, string contrasena)
        {
            lock (bloqueo)
            {
                if (SistemaConfigurado() || File.Exists(archivo))
                {
                    throw new InvalidOperationException(
                        "El sistema ya fue configurado.");
                }

                Usuario usuario = CrearUsuario(
                    nombreUsuario, contrasena);

                List<Usuario> usuarios = new List<Usuario>
        {
            usuario
        };

                GuardarUsuarios(usuarios);
                MarcarSistemaConfigurado();
            }
        }

        private void ValidarContrasenaSegura(
    string nombreUsuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(contrasena) ||
                contrasena.Length < 8 ||
                contrasena.Length > 128)
            {
                throw new ArgumentException(
                    "La contraseña debe tener entre 8 y 128 caracteres.");
            }

            string valor = contrasena.Trim().ToLowerInvariant();

            string[] contrasenasComunes =
            {
        "12345678",
        "123456789",
        "1234567890",
        "87654321",
        "password",
        "password123",
        "contrasena",
        "contraseña",
        "admin123",
        "admin1234",
        "administrador",
        "qwerty123",
        "qwertyuiop",
        "abcdefgh",
        "abc12345",
        "iloveyou",
        "homesafe",
        "homesafe123",
        "mishin123"
    };

            if (contrasenasComunes.Contains(valor))
            {
                throw new ArgumentException(
                    "Esta contraseña es demasiado común. Elige otra.");
            }

            if (string.Equals(
                valor,
                nombreUsuario.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "La contraseña no puede ser igual al usuario.");
            }

            if (valor.Distinct().Count() == 1)
            {
                throw new ArgumentException(
                    "No utilices un mismo carácter repetidamente.");
            }

            string[] secuencias =
            {
        "01234567890123456789",
        "98765432109876543210",
        "abcdefghijklmnopqrstuvwxyz",
        "zyxwvutsrqponmlkjihgfedcba"
    };

            if (secuencias.Any(s => s.Contains(valor)))
            {
                throw new ArgumentException(
                    "No utilices secuencias de caracteres predecibles.");
            }
        }
    }
}