using Datos.IRepositorios.Reportes;
using Entidades.DTO.Reportes;
using Entidades.Generales;

namespace Negocios.Repositorios.Reportes
{
    public class ReportesNegocios
    {
        private readonly IReportesRepositorio _reportesRepositorio;

        public ReportesNegocios(IReportesRepositorio reportesRepositorio)
        {
            _reportesRepositorio = reportesRepositorio;
        }

        public async Task<ResultadoAcciones<ReporteEstadisticasDTO>> GenerarReporteEstadisticas(FiltrosReporteDTO filtros)
        {
            var resultadoValidacion = ValidarFiltros(filtros);
            if (!resultadoValidacion.Resultado)
                return new ResultadoAcciones<ReporteEstadisticasDTO>
                {
                    Resultado = false,
                    Mensajes = resultadoValidacion.Mensajes
                };

            try
            {
                return await _reportesRepositorio.GenerarReporteEstadisticas(filtros);
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<ReporteEstadisticasDTO>
                {
                    Resultado = false,
                    Mensajes = { "Error en la capa de negocios al generar reporte de estadísticas.", ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<List<ReporteAsistenciaDTO>>> GenerarReporteAsistencia(FiltrosReporteDTO filtros)
        {
            var resultadoValidacion = ValidarFiltros(filtros);
            if (!resultadoValidacion.Resultado)
                return new ResultadoAcciones<List<ReporteAsistenciaDTO>>
                {
                    Resultado = false,
                    Mensajes = resultadoValidacion.Mensajes
                };

            try
            {
                return await _reportesRepositorio.GenerarReporteAsistencia(filtros);
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<List<ReporteAsistenciaDTO>>
                {
                    Resultado = false,
                    Mensajes = { "Error en la capa de negocios al generar reporte de asistencia.", ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<List<ReporteActividadesDTO>>> GenerarReporteActividades(FiltrosReporteDTO filtros)
        {
            var resultadoValidacion = ValidarFiltros(filtros);
            if (!resultadoValidacion.Resultado)
                return new ResultadoAcciones<List<ReporteActividadesDTO>>
                {
                    Resultado = false,
                    Mensajes = resultadoValidacion.Mensajes
                };

            try
            {
                return await _reportesRepositorio.GenerarReporteActividades(filtros);
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<List<ReporteActividadesDTO>>
                {
                    Resultado = false,
                    Mensajes = { "Error en la capa de negocios al generar reporte de actividades.", ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<ReporteCompletoDTO>> GenerarReporteCompleto(FiltrosReporteDTO filtros)
        {
            var resultadoValidacion = ValidarFiltros(filtros);
            if (!resultadoValidacion.Resultado)
                return new ResultadoAcciones<ReporteCompletoDTO>
                {
                    Resultado = false,
                    Mensajes = resultadoValidacion.Mensajes
                };

            try
            {
                // Validar que existan datos para los filtros aplicados
                var hayDatos = await _reportesRepositorio.ValidarDisponibilidadDatos(filtros);
                if (!hayDatos)
                {
                    return new ResultadoAcciones<ReporteCompletoDTO>
                    {
                        Resultado = false,
                        Mensajes = { "No se encontraron datos que coincidan con los filtros aplicados." }
                    };
                }

                return await _reportesRepositorio.GenerarReporteCompleto(filtros);
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<ReporteCompletoDTO>
                {
                    Resultado = false,
                    Mensajes = { "Error en la capa de negocios al generar reporte completo.", ex.Message }
                };
            }
        }

        public async Task<List<string>> ObtenerCarrerasDisponibles()
        {
            try
            {
                return await _reportesRepositorio.ObtenerCarrerasDisponibles();
            }
            catch
            {
                return new List<string>();
            }
        }

        public async Task<List<string>> ObtenerModalidadesDisponibles()
        {
            try
            {
                return await _reportesRepositorio.ObtenerModalidadesDisponibles();
            }
            catch
            {
                return new List<string>();
            }
        }

        public async Task<List<string>> ObtenerPeriodosDisponibles()
        {
            try
            {
                return await _reportesRepositorio.ObtenerPeriodosDisponibles();
            }
            catch
            {
                return new List<string>();
            }
        }

        public async Task<List<string>> ObtenerFacultadesDisponibles()
        {
            try
            {
                return await _reportesRepositorio.ObtenerFacultadesDisponibles();
            }
            catch
            {
                return new List<string>();
            }
        }

        public async Task<List<int>> ObtenerSemestresDisponibles()
        {
            try
            {
                return await _reportesRepositorio.ObtenerSemestresDisponibles();
            }
            catch
            {
                return new List<int>();
            }
        }

        private ResultadoAcciones ValidarFiltros(FiltrosReporteDTO filtros)
        {
            var resultado = new ResultadoAcciones { Resultado = true };

            if (filtros == null)
            {
                resultado.Mensajes.Add("Los filtros no pueden ser nulos.");
                resultado.Resultado = false;
                return resultado;
            }

            // Validar rango de fechas
            if (filtros.FechaInicio.HasValue && filtros.FechaFin.HasValue)
            {
                if (filtros.FechaInicio > filtros.FechaFin)
                {
                    resultado.Mensajes.Add("La fecha de inicio no puede ser mayor que la fecha de fin.");
                    resultado.Resultado = false;
                }

                var rangoMaximo = TimeSpan.FromDays(365 * 2); // 2 años máximo
                if (filtros.FechaFin - filtros.FechaInicio > rangoMaximo)
                {
                    resultado.Mensajes.Add("El rango de fechas no puede ser mayor a 2 años.");
                    resultado.Resultado = false;
                }
            }

            // Validar semestre
            if (filtros.Semestre.HasValue && (filtros.Semestre < 1 || filtros.Semestre > 12))
            {
                resultado.Mensajes.Add("El semestre debe estar entre 1 y 12.");
                resultado.Resultado = false;
            }

            // Validar que al menos un filtro esté aplicado para evitar consultas muy pesadas
            var tieneAlgunFiltro = !string.IsNullOrEmpty(filtros.Carrera) ||
                                   !string.IsNullOrEmpty(filtros.Modalidad) ||
                                   !string.IsNullOrEmpty(filtros.Periodo) ||
                                   !string.IsNullOrEmpty(filtros.Facultad) ||
                                   filtros.Semestre.HasValue ||
                                   filtros.FechaInicio.HasValue ||
                                   filtros.FechaFin.HasValue;

            if (!tieneAlgunFiltro)
            {
                // Permitir consultas sin filtros pero advertir sobre el rendimiento
                resultado.Mensajes.Add("Advertencia: No se han aplicado filtros. La consulta puede tomar tiempo en procesar.");
            }

            return resultado;
        }
    }
}