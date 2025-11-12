using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using Microsoft.EntityFrameworkCore;
using Datos.IRepositorios.HoraUniversitaria;

namespace Datos.Repositorios.HoraUniversitaria
{
    public class ActividadRepositorio(D_ContextoBD contextoBD) : IActividadRepositorio
    {
        private readonly D_ContextoBD _contextoBD = contextoBD;

        public async Task<ResultadoAcciones<E_Actividad>> InsertarActividad(E_Actividad actividad)
        {
            using var transaction = await _contextoBD.Database.BeginTransactionAsync();
            try
            {
                await _contextoBD.Actividades.AddAsync(actividad);
                await _contextoBD.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ResultadoAcciones<E_Actividad>
                {
                    Entidad = actividad,
                    Resultado = true,
                    Mensajes = { "La actividad fue agregada correctamente." }
                };
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoAcciones<E_Actividad>
                {
                    Resultado = false,
                    Mensajes = {
                        "Error al guardar la actividad en la base de datos.",
                        ex.InnerException?.Message ?? ex.Message
                    }
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoAcciones<E_Actividad>
                {
                    Resultado = false,
                    Mensajes = { "Error inesperado: " + ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones> BorrarActividad(int idActividad)
        {
            using var transaction = await _contextoBD.Database.BeginTransactionAsync();
            try
            {
                var actividadExist = await ObtenerActividadPorId(idActividad);
                if (!actividadExist.Resultado || actividadExist.Entidad == null)
                {
                    return actividadExist;
                }

                AsistenciaRepositorio asistenciaRepositorio = new AsistenciaRepositorio(contextoBD);

                var asistencias = await asistenciaRepositorio.ObtenerAsistenciasPorActividad(idActividad);

                if (asistencias.Any())
                {
                    return new ResultadoAcciones()
                    {
                        Mensajes = { "El actividad no se puede eliminar, tiene asistencias asociadas" },
                        Resultado = false
                    };
                }

                var actividad = actividadExist.Entidad;

                _contextoBD.Actividades.Remove(actividad);
                await _contextoBD.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ResultadoAcciones { Resultado = true };
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoAcciones
                {
                    Resultado = false,
                    Mensajes = {
                        "Error al borrar la actividad.",
                        ex.InnerException?.Message ?? ex.Message
                    }
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoAcciones
                {
                    Resultado = false,
                    Mensajes = { "Error inesperado: " + ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<E_Actividad>> ModificarActividad(E_Actividad actividad)
        {
            using var transaction = await _contextoBD.Database.BeginTransactionAsync();
            try
            {
                var actividadEnBD = await _contextoBD.Actividades
                    .FirstOrDefaultAsync(a => a.IdActividad == actividad.IdActividad);

                if (actividadEnBD == null)
                {
                    return new ResultadoAcciones<E_Actividad>
                    {
                        Resultado = false,
                        Mensajes = { "La actividad que se quiere modificar no existe." }
                    };
                }

                _contextoBD.Entry(actividadEnBD).CurrentValues.SetValues(actividad);
                await _contextoBD.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ResultadoAcciones<E_Actividad>
                {
                    Entidad = actividadEnBD,
                    Resultado = true
                };
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoAcciones<E_Actividad>
                {
                    Resultado = false,
                    Mensajes = {
                        "Error al actualizar la actividad.",
                        ex.InnerException?.Message ?? ex.Message
                    }
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoAcciones<E_Actividad>
                {
                    Resultado = false,
                    Mensajes = { "Error inesperado: " + ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<E_Actividad>> ObtenerActividadPorId(int idActividad)
        {
            try
            {
                var actividad = await _contextoBD.Actividades
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.IdActividad == idActividad);

                if (actividad == null)
                {
                    return new ResultadoAcciones<E_Actividad>
                    {
                        Resultado = false,
                        Mensajes = { $"No se encontró la actividad con ID {idActividad}." }
                    };
                }

                return new ResultadoAcciones<E_Actividad>
                {
                    Entidad = actividad,
                    Resultado = true
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<E_Actividad>
                {
                    Resultado = false,
                    Mensajes = { "Error al obtener la actividad: " + ex.Message }
                };
            }
        }

        /// <summary>
        /// Obtiene todas las actividades asociadas a una hora universitaria especificada por su ID.
        /// </summary>
        /// <param name="idHoraUniversitaria">El ID de la hora universitaria para la que se quieren obtener las actividades.</param>
        /// <returns>Un enumerable con las actividades asociadas a la hora universitaria especificada.</returns>
        public async Task<IEnumerable<E_Actividad>> ObtenerTodasLasActividadesHU(int idHoraUniversitaria)
        {
            return await _contextoBD.Actividades
                .Where(a => a.IdHoraUniversitaria == idHoraUniversitaria)
                .AsNoTracking()
                .OrderBy(a => a.HoraUniversitaria.Fecha)
                .ToListAsync();
        }

        public async Task<IEnumerable<E_Actividad>> ObtenerActividadesPorIds(List<int> idActividades)
        {
            return await _contextoBD.Actividades
                .Where(a => idActividades.Contains(a.IdActividad))
                .AsNoTracking()
                .OrderBy(a => a.HoraUniversitaria.Fecha)
                .ToListAsync();
        }
    }
}
