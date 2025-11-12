using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using Microsoft.EntityFrameworkCore;
using Datos.IRepositorios.HoraUniversitaria;

namespace Datos.Repositorios.HoraUniversitaria
{
    public class HoraUniversitariaRepositorio(D_ContextoBD contextoBD) : IHoraUniversitariaRepositorio
    {
        private readonly D_ContextoBD _contextoBD = contextoBD;

        public async Task<ResultadoAcciones<E_HoraUniversitaria>> InsertarHoraUniversitaria(E_HoraUniversitaria horaUniversitaria)
        {
            using var transaction = await _contextoBD.Database.BeginTransactionAsync();
            try
            {
                await _contextoBD.HoraUniversitaria.AddAsync(horaUniversitaria);
                await _contextoBD.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ResultadoAcciones<E_HoraUniversitaria>
                {
                    Entidad = horaUniversitaria,
                    Resultado = true,
                    Mensajes = { "La hora universitaria fue agregada correctamente." }
                };
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoAcciones<E_HoraUniversitaria>
                {
                    Resultado = false,
                    Mensajes = {
                        "Error al guardar la hora universitaria en la base de datos.",
                        ex.InnerException?.Message ?? ex.Message
                    }
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoAcciones<E_HoraUniversitaria>
                {
                    Resultado = false,
                    Mensajes = { "Error inesperado: " + ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones> BorrarHoraUniversitaria(int idHoraUniversitaria)
        {
            using var transaction = await _contextoBD.Database.BeginTransactionAsync();
            try
            {
                var horaExist = await ObtenerHoraUniversitariaPorId(idHoraUniversitaria);
                if (!horaExist.Resultado || horaExist.Entidad == null)
                {
                    return horaExist;
                }

                ActividadRepositorio actividadRepositorio = new ActividadRepositorio(contextoBD);

                var actividades = await actividadRepositorio.ObtenerTodasLasActividadesHU(idHoraUniversitaria);

                if (actividades.Any())
                {
                    return new ResultadoAcciones()
                    {
                        Mensajes = { "La hora universitaria no se puede eliminar, tiene actividades asociadas" },
                        Resultado = false
                    };
                }

                var hora = horaExist.Entidad;

                _contextoBD.HoraUniversitaria.Remove(hora);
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
                        "Error al borrar la hora universitaria.",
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

        public async Task<ResultadoAcciones<E_HoraUniversitaria>> ModificarHoraUniversitaria(E_HoraUniversitaria horaUniversitaria)
        {
            using var transaction = await _contextoBD.Database.BeginTransactionAsync();
            try
            {
                var horaEnBD = await _contextoBD.HoraUniversitaria
                    .FirstOrDefaultAsync(h => h.IdHoraUniversitaria == horaUniversitaria.IdHoraUniversitaria);

                if (horaEnBD == null)
                {
                    return new ResultadoAcciones<E_HoraUniversitaria>
                    {
                        Resultado = false,
                        Mensajes = { "La hora universitaria que se quiere modificar no existe." }
                    };
                }

                _contextoBD.Entry(horaEnBD).CurrentValues.SetValues(horaUniversitaria);
                await _contextoBD.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ResultadoAcciones<E_HoraUniversitaria>
                {
                    Entidad = horaEnBD,
                    Resultado = true
                };
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoAcciones<E_HoraUniversitaria>
                {
                    Resultado = false,
                    Mensajes = {
                        "Error al actualizar la hora universitaria.",
                        ex.InnerException?.Message ?? ex.Message
                    }
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ResultadoAcciones<E_HoraUniversitaria>
                {
                    Resultado = false,
                    Mensajes = { "Error inesperado: " + ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<E_HoraUniversitaria>> ObtenerHoraUniversitariaPorId(int idHoraUniversitaria)
        {
            try
            {
                var hora = await _contextoBD.HoraUniversitaria
                    .AsNoTracking()
                    .FirstOrDefaultAsync(h => h.IdHoraUniversitaria == idHoraUniversitaria);

                if (hora == null)
                {
                    return new ResultadoAcciones<E_HoraUniversitaria>
                    {
                        Resultado = false,
                        Mensajes = { $"No se encontró la hora universitaria con ID {idHoraUniversitaria}." }
                    };
                }

                return new ResultadoAcciones<E_HoraUniversitaria>
                {
                    Entidad = hora,
                    Resultado = true
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<E_HoraUniversitaria>
                {
                    Resultado = false,
                    Mensajes = { "Error al obtener la hora universitaria: " + ex.Message }
                };
            }
        }

        public async Task<IEnumerable<E_HoraUniversitaria>> ObtenerTodasLasHoraUniversitarias()
        {
            return await _contextoBD.HoraUniversitaria
                .AsNoTracking()
                .OrderBy(h => h.Fecha)
                .ToListAsync();
        }

        public async Task<ResultadoAcciones<string>> ObtenerUltimoPeriodo()
        {
            try
            {
                var hora = await _contextoBD.HoraUniversitaria
                    .AsNoTracking()
                    .OrderByDescending(h => h.Fecha)
                    .FirstOrDefaultAsync();

                if (hora == null)
                {
                    return new ResultadoAcciones<string>()
                    {
                        Resultado = false,
                        Mensajes = { "No se encontró ningún registro de HoraUniversitaria." },
                    };
                }

                return new ResultadoAcciones<string>()
                {
                    Resultado = true,
                    Mensajes = { "Periodo obtenido correctamente." },
                    Entidad = hora.Periodo,
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<string>
                {
                    Resultado = false,
                    Mensajes = { "Error al obtener el ultimo periodo: " + ex.Message }
                };
            }

        }
    }
}
