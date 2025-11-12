using Datos.IRepositorios.HoraUniversitaria;
using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Repositorios.HoraUniversitaria
{
    public class AsistenciaRepositorio(D_ContextoBD contextoBD) : IAsistenciaRepositorio
    {
        private readonly D_ContextoBD _contextoBD = contextoBD;

        public async Task<ResultadoAcciones<E_Asistencia>> TomarAsistencia(string matricula, int idActividad)
        {
            using var transaction = await _contextoBD.Database.BeginTransactionAsync();
            try
            {
                AlumnoRepositorio alumnoRepositorio = new AlumnoRepositorio(_contextoBD);

                var alumnoExist = await alumnoRepositorio.ObtenerAlumnoPorMatricula(matricula);

                if (!alumnoExist.Resultado || alumnoExist.Entidad == null)
                {
                    return new ResultadoAcciones<E_Asistencia>()
                    {
                        Resultado = false,
                        Mensajes = { "No existe un alumno con esa matricula" }
                    };
                }

                var alumno = alumnoExist.Entidad;

                var asistenciaExist = await ObtenerAsistencia(alumno.IdAlumno, idActividad);

                if (asistenciaExist.Resultado)
                {
                    return new ResultadoAcciones<E_Asistencia>()
                    {
                        Resultado = false,
                        Mensajes = { "El alumno ya tiene una asitencia para esta actividad" }
                    };
                }

                E_Asistencia asistencia = new E_Asistencia()
                {
                    IdActividad = idActividad,
                    IdAlumno = alumno.IdAlumno,
                };

                await _contextoBD.Asistencias.AddAsync(asistencia);
                await _contextoBD.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ResultadoAcciones<E_Asistencia>
                {
                    Entidad = asistencia,
                    Resultado = true,
                    Mensajes = { "La asistencia fue agregada correctamente." }
                };
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoAcciones<E_Asistencia>
                {
                    Resultado = false,
                    Mensajes = {
                        "Error al guardar la asistencia en la base de datos.",
                        ex.InnerException?.Message ?? ex.Message
                    }
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoAcciones<E_Asistencia>
                {
                    Resultado = false,
                    Mensajes = { "Error inesperado: " + ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<E_Asistencia>> ObtenerAsistencia(int idAlumno, int idActividad)
        {
            try
            {
                var asistencia = await _contextoBD.Asistencias
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.IdAlumno == idAlumno
                        && a.IdActividad == idActividad);

                if (asistencia == null)
                {
                    return new ResultadoAcciones<E_Asistencia>
                    {
                        Resultado = false,
                        Mensajes = { $"El alumno con ID {idAlumno} no tiene asistencia en la actividad con ID {idActividad}." }
                    };
                }

                return new ResultadoAcciones<E_Asistencia>
                {
                    Entidad = asistencia,
                    Resultado = true
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<E_Asistencia>
                {
                    Resultado = false,
                    Mensajes = { "Error al obtener la asistencia: " + ex.Message }
                };
            }
        }

        public async Task<IEnumerable<E_Asistencia>> ObtenerAsistenciasPorAlumnoPeriodo(int idAlumno, string periodo)
        {
            return await _contextoBD.Asistencias
                .Where(a => a.IdAlumno == idAlumno)
                .Where(a => a.Actividad.HoraUniversitaria.Periodo == periodo)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<E_Asistencia>> ObtenerAsistenciasPorActividad(int idActividad)
        {
            return await _contextoBD.Asistencias
                .Where(a => a.IdActividad == idActividad)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<int>> ObtenerIdsAlumnoCertificados(string periodo)
        {
            return await _contextoBD.Asistencias
                .Where(a => a.Actividad.HoraUniversitaria.Periodo == periodo)
                .GroupBy(a => a.IdAlumno)
                .Where(g => g.Count() >= 8)
                .Select(g => g.Key)
                .ToListAsync();
        }
    }
}
