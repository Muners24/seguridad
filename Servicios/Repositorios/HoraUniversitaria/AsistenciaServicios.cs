using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using Negocios.Repositorios.HoraUniversitaria;
using Datos.IRepositorios.HoraUniversitaria;

namespace Servicios.Repositorios.HoraUniversitaria
{
    public class AsistenciaServicios
    {
        readonly private AsistenciaNegocios _asistenciaNegocios;
        readonly private IAlumnoRepositorio _alumnoRepositorio;
        readonly private IUsuarioRepositorio _usuarioRepositorio;
        
        public AsistenciaServicios(
            AsistenciaNegocios asistenciaNegocios,
            IAlumnoRepositorio alumnoRepositorio,
            IUsuarioRepositorio usuarioRepositorio)
        {
            _asistenciaNegocios = asistenciaNegocios;
            _alumnoRepositorio = alumnoRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
        }
        
        public async Task<ResultadoAcciones<E_Asistencia>> TomarAsistencia(string matricula, int idActividad)
        {
            return await _asistenciaNegocios.TomarAsistencia(matricula, idActividad);
        }
        
        public class DatosAlumno
        {
            public string Nombre { get; set; }
            public string Correo { get; set; }
        }

        public async Task<ResultadoAcciones<DatosAlumno>> ObtenerNombreAlumnoPorMatricula(string matricula)
        {
            // Obtener el alumno por matricula
            var alumnoResult = await _alumnoRepositorio.ObtenerAlumnoPorMatricula(matricula);
        
            if (!alumnoResult.Resultado || alumnoResult.Entidad == null)
            {
                return new ResultadoAcciones<DatosAlumno>
                {
                    Resultado = false,
                    Mensajes = { $"No se encontró un alumno con la matrícula {matricula}" }
                };
            }
        
            // Obtener el usuario asociado al alumno
            var usuarioResult = await _usuarioRepositorio.ObtenerUsuarioPorId(alumnoResult.Entidad.IdUsuario);
        
            if (!usuarioResult.Resultado || usuarioResult.Entidad == null)
            {
                return new ResultadoAcciones<DatosAlumno>
                {
                    Resultado = false,
                    Mensajes = { "El alumno no está asociado a un usuario" }
                };
            }
        
            // Retornar el nombre y correo del usuario
            return new ResultadoAcciones<DatosAlumno>
            {
                Resultado = true,
                Entidad = new DatosAlumno
                {
                    Nombre = usuarioResult.Entidad.Nombre,
                    Correo = usuarioResult.Entidad.Correo
                }
            };
        }
    }
}
