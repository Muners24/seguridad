using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using Negocios.Repositorios.HoraUniversitaria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios.Repositorios.HoraUniversitaria
{
    public class UsuarioServicios
    {
        private readonly UsuarioNegocios _usuarioNegocios;
        private readonly UsuarioSesionService _usuarioSesionService;
        
        public UsuarioServicios(
            UsuarioNegocios usuarioNegocios,
            UsuarioSesionService usuarioSesionService)
        {
            _usuarioNegocios = usuarioNegocios;
            _usuarioSesionService = usuarioSesionService;
        }

        public async Task<IEnumerable<E_Usuario>> ListarDocentes()
        {
            return await _usuarioNegocios.ListarDocentes();
        }
        
        public async Task<ResultadoAcciones<E_Usuario>> Login(string correo, string contraseña)
        {
            var resultado = await _usuarioNegocios.Login(correo, contraseña);
            
            if (resultado.Resultado && resultado.Entidad != null)
            {
                // Guardar los datos del usuario en el servicio de sesión
                _usuarioSesionService.IdUsuario = resultado.Entidad.IdUsuario;
                _usuarioSesionService.IdRol = resultado.Entidad.IdRol;
                _usuarioSesionService.Nombre = resultado.Entidad.Nombre;
                _usuarioSesionService.Correo = resultado.Entidad.Correo;
            }
            
            return resultado;
        }
        
        // Método para cerrar sesión
        public void CerrarSesion()
        {
            _usuarioSesionService.IdUsuario = 0;
            _usuarioSesionService.IdRol = 0;
            _usuarioSesionService.Nombre = string.Empty;
            _usuarioSesionService.Correo = string.Empty;
        }
        
        // Método para verificar si el usuario está autenticado
        public bool EstaAutenticado()
        {
            return _usuarioSesionService.IdUsuario > 0;
        }
        public async Task<ResultadoAcciones> SolicitudRecuperarContraseña(string correo)
        {
            return await _usuarioNegocios.SolicitarRecuperacion(correo);
        }

        public int GetIdByToken(string token)
        {
            return _usuarioNegocios.GetIdByToken(token);
        }

        public async Task<ResultadoAcciones<E_Usuario>> CambiarContraseña(E_Usuario usuarioActualizado)
        {
            return await _usuarioNegocios.ActualizarContraseña(usuarioActualizado);
        }

        public async Task<ResultadoAcciones<E_Usuario>> ObtenerAlumnoPorId(int id)
        {
            return await _usuarioNegocios.ObtenerAlumnoPorId(id);
        }
    }
}