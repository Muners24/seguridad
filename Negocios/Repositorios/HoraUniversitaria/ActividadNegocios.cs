using Datos.IRepositorios.HoraUniversitaria;
using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocios.Repositorios.Actividad
{
    public class ActividadNegocios
    {
        private readonly IActividadRepositorio _actividadRepositorio;
        private readonly IAsistenciaRepositorio _asistenciaRepositorio;
        private readonly IAlumnoRepositorio _alumnoRepositorio;
        private readonly IHoraUniversitariaRepositorio _huRepositorio;
        public ActividadNegocios(
            IActividadRepositorio actividadRepositorio,
            IAsistenciaRepositorio asistenciaRepositorio,
            IAlumnoRepositorio alumnoRepositorio,
            IHoraUniversitariaRepositorio huRepositorio)
        {
            _actividadRepositorio = actividadRepositorio;
            _asistenciaRepositorio = asistenciaRepositorio;
            _alumnoRepositorio = alumnoRepositorio;
            _huRepositorio = huRepositorio;
        }

        public async Task<ResultadoAcciones> InsertarActividad(E_Actividad actividad)
        {

            var resultadoValidacion = ValidarActividad(actividad);
            if (!resultadoValidacion.Resultado)
                return resultadoValidacion;

            try
            {
                return await _actividadRepositorio.InsertarActividad(actividad);
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones
                {
                    Mensajes = { "Error al insertar la actividad.", ex.Message },
                    Resultado = false
                };
            }
        }

        public async Task<ResultadoAcciones> BorrarActividad(int idActividad)
        {
            if (idActividad <= 0)
            {
                return new ResultadoAcciones
                {
                    Mensajes = { "El ID de la actividad no es válido." },
                    Resultado = false
                };
            }
            var actividadExist = await _actividadRepositorio.ObtenerActividadPorId(idActividad);

            if (!actividadExist.Resultado || actividadExist.Entidad == null)
            {
                return actividadExist;
            }

            var asistencias = await _asistenciaRepositorio.ObtenerAsistenciasPorActividad(idActividad);

            if (asistencias.Any())
            {
                return new ResultadoAcciones()
                {
                    Mensajes = { "El actividad no se puede eliminar, tiene asistencias asociadas" },
                    Resultado = false
                };
            }

            try
            {
                return await _actividadRepositorio.BorrarActividad(idActividad);
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones
                {
                    Mensajes = { "Error inesperado al eliminar la actividad.", ex.Message },
                    Resultado = false
                };
            }
        }

        public async Task<ResultadoAcciones> ModificarActividad(E_Actividad Actividad)
        {
            if (Actividad == null || Actividad.IdActividad <= 0)
            {
                return new ResultadoAcciones
                {
                    Mensajes = { "Datos inválidos para la hora universitaria." },
                    Resultado = false
                };
            }

            var resultadoValidacion = ValidarActividad(Actividad);
            if (!resultadoValidacion.Resultado)
                return resultadoValidacion;

            var exist = await _actividadRepositorio.ObtenerActividadPorId(Actividad.IdActividad);
            if (!exist.Resultado)
            {
                return exist;
            }

            try
            {
                return await _actividadRepositorio.ModificarActividad(Actividad);
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones
                {
                    Mensajes = { "Error al modificar la actividad.", ex.Message },
                    Resultado = false
                };
            }
        }

        public async Task<ResultadoAcciones<E_Actividad>> ObtenerActividadPorId(int idActividad)
        {
            if (idActividad <= 0)
            {
                return new ResultadoAcciones<E_Actividad>
                {
                    Mensajes = { "El ID no es válido." },
                    Resultado = false
                };
            }

            try
            {
                return await _actividadRepositorio.ObtenerActividadPorId(idActividad);
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<E_Actividad>
                {
                    Mensajes = { "Error al obtener la actividad.", ex.Message },
                    Resultado = false
                };
            }
        }

        public async Task<IEnumerable<E_Actividad>> ObtenerTodasLasActividadesHU(int idHoraUniversitaria)
        {
            try
            {
                return await _actividadRepositorio.ObtenerTodasLasActividadesHU(idHoraUniversitaria);
            }
            catch
            {
                return [];
            }
        }

        public async Task<IEnumerable<E_Actividad>> ListarActividadesAlumnoUltimoPeriodo(int idUsuario)
        {
            var alumnoExist = await _alumnoRepositorio.ObtenerAlumnoPorIdUsuario(idUsuario);

            if(!alumnoExist.Resultado || alumnoExist.Entidad == null)
                return [];

            var periodoExist = await _huRepositorio.ObtenerUltimoPeriodo();

            if(!periodoExist.Resultado || periodoExist.Entidad == null)
                return [];

            var alumno = alumnoExist.Entidad;
            var periodo = periodoExist.Entidad;
            Console.WriteLine(periodo);

            var asistencias = await _asistenciaRepositorio.ObtenerAsistenciasPorAlumnoPeriodo(alumno.IdAlumno, periodo);

            if(!asistencias.Any())
                return [];

            var idsActividad = asistencias
                .Select(a => a.IdActividad)
                .Distinct()
                .ToList();

            return await _actividadRepositorio.ObtenerActividadesPorIds(idsActividad);
        }

        private static ResultadoAcciones ValidarActividad(E_Actividad actividad)
        {
            ResultadoAcciones resultado = new() { Resultado = true };

            if (actividad == null)
            {
                resultado.Mensajes.Add("La actividad no es válida.");
                resultado.Resultado = false;
                return resultado;
            }

            if (string.IsNullOrWhiteSpace(actividad.NombreActividad))
            {
                resultado.Mensajes.Add("El nombre de la actividad es obligatorio.");
                resultado.Resultado = false;
            }

            if (string.IsNullOrWhiteSpace(actividad.LugarAsignado))
            {
                resultado.Mensajes.Add("El lugar asignado es obligatorio.");
                resultado.Resultado = false;
            }

            if (string.IsNullOrWhiteSpace(actividad.Horario))
            {
                resultado.Mensajes.Add("El horario de la actividad es obligatorio.");
                resultado.Resultado = false;
            }            if (string.IsNullOrWhiteSpace(actividad.Modalidad))
            {
                resultado.Mensajes.Add("La modalidad de la actividad es obligatoria.");
                resultado.Resultado = false;
            }

            if (actividad.IdHoraUniversitaria <= 0)
            {
                resultado.Mensajes.Add("Debe seleccionarse una hora universitaria.");
                resultado.Resultado = false;
            }

            if (actividad.IdUsuario <= 0)
            {
                resultado.Mensajes.Add("Debe asignarse un docente responsable.");
                resultado.Resultado = false;
            }

            return resultado;
        }
    }
}
