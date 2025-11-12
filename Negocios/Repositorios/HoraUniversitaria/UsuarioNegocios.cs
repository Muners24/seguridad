using Datos.IRepositorios.HoraUniversitaria;
using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.DataProtection;

namespace Negocios.Repositorios.HoraUniversitaria
{
    public class UsuarioNegocios
    {
        private readonly Correo _correoNegocios;
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly string _baseUrl;
        private readonly IConfiguration _config; 
        private readonly IDataProtector _dataProtector;
        public UsuarioNegocios(IDataProtectionProvider dataProtectionProvider, IConfiguration config, IUsuarioRepositorio usuarioRepositorio, Correo correoNegocios)
        {
            _config = config;
            _correoNegocios = correoNegocios;
            _usuarioRepositorio = usuarioRepositorio;
            _baseUrl = _config["App:BaseUrl"] ?? "https://localhost:7000";
            _dataProtector = dataProtectionProvider.CreateProtector("UserIdEncryptionPurpose");
        }

        public async Task<IEnumerable<E_Usuario>> ListarDocentes()
        {
            try
            {
                return await _usuarioRepositorio.ListarDocentes();
            }
            catch
            {
                return [];
            }
        }
        public async Task<ResultadoAcciones<E_Usuario>> ObtenerAlumnoPorId(int id)
        {
            return await _usuarioRepositorio.ObtenerUsuarioPorId(id);
        }

        public async Task<ResultadoAcciones<E_Usuario>> Login(string correo, string contraseña)
        {
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(contraseña))
            {
                return new ResultadoAcciones<E_Usuario>
                {
                    Resultado = false,
                    Mensajes = { "El correo y la contraseña son obligatorios." }
                };
            }
            
            return await _usuarioRepositorio.Login(correo, contraseña);
        }

        public async Task<ResultadoAcciones<E_Usuario>> ActualizarContraseña(E_Usuario usuarioActualizado)
        {
            var uEncontrado = await _usuarioRepositorio.ObtenerUsuarioPorId(usuarioActualizado.IdUsuario);
            if (uEncontrado.Resultado == false)
            {
                uEncontrado.Mensajes = new List<string> { "Usuario no encontrado" };
                return uEncontrado;
            }

            var u = await _usuarioRepositorio.ActualizarUsuario(usuarioActualizado);

            if (u.Resultado == false)
            {
                u.Mensajes = new List<string> { "Error al actualizar la contraseña" };
                return u;
            }

            if (u.Entidad == null)
            {
                u.Mensajes = new List<string> { "Usuario no encontrado" };
                u.Resultado = false;
                return u;
            } 

            return u;
        }

        public async Task<ResultadoAcciones> SolicitarRecuperacion(string correoDestino)
        {
            ResultadoAcciones res = new ResultadoAcciones();
            var u = await _usuarioRepositorio.ObtenerUsuarioPorCorreo(correoDestino);

            if (u.Resultado == false)
            {
                res.Resultado = false;
                res.Mensajes = new List<string> {"No existe un usuario con ese correo" };
                return res;
            }   

            if(u.Entidad == null)
            {
                res.Resultado = false;
                res.Mensajes = new List<string> { "No existe un usuario con ese correo" };
                return res;
            }


            string token = GenerarTokenId(u.Entidad.IdUsuario);
            DateTime expiracion = DateTime.UtcNow.AddMinutes(15);

            string urlRecuperacion = $"{_baseUrl}/CambiarContraseña/{token}";

            string subject = "Restablecimiento de Contraseña - Hora Universitaria";
            string bodyHtml = $@"
                <html>
                <body>
                    <h2>Solicitud de Restablecimiento de Contraseña</h2>
                    <p>Hola,</p>
                    <p>Hemos recibido una solicitud para restablecer la contraseña de tu cuenta. Haz clic en el siguiente enlace para continuar:</p>
                    <p style='margin: 20px 0;'>
                        <a href='{urlRecuperacion}' 
                           style='background-color: #00723F; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; font-weight: bold;'>
                           Restablecer Contraseña
                        </a>
                    </p>
                    <p>Este enlace es válido por 15 minutos. Si no solicitaste este cambio, ignora este correo.</p>
                    <p>Atentamente, <br/>Equipo de Hora Universitaria</p>
                </body>
                </html>";
            // --------------------------------------------------------------------------------

   
            bool envioExitoso = await _correoNegocios.EnviarCorreo(correoDestino, subject, bodyHtml, true);

            if (envioExitoso)
            {
                res.Resultado = true;
                res.Mensajes = new List<string> { "Link de recuperación enviado con éxito."};
                return res;
            }
            else
            {
                
                res.Resultado =false;
                res.Mensajes = new List<string> { "Error al enviar el correo. Por favor, inténtalo de nuevo." };
                return res;
            }
        }

        public string GenerarTokenId(int userId)
        {
            string idAsString = userId.ToString();
            return _dataProtector.Protect(idAsString);
        }

        public int GetIdByToken(string encryptedToken)
        {
            try
            {
                string idAsString = _dataProtector.Unprotect(encryptedToken);
                return int.Parse(idAsString);
            }
            catch (CryptographicException)
            {
                return 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
