using Datos.IRepositorios.Reportes;
using Entidades.DTO.Reportes;
using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using Microsoft.EntityFrameworkCore;

namespace Datos.Repositorios.Reportes
{
    public class ReportesRepositorio : IReportesRepositorio
    {
        private readonly D_ContextoBD _contextoBD;

        public ReportesRepositorio(D_ContextoBD contextoBD)
        {
            _contextoBD = contextoBD;
        }
        public async Task<ResultadoAcciones<ReporteEstadisticasDTO>> GenerarReporteEstadisticas(FiltrosReporteDTO filtros)
        {
            try
            {
                var query = await ObtenerQueryBase(filtros);

                var totalHorasUniversitarias = await _contextoBD.HoraUniversitaria
                    .Where(h => string.IsNullOrEmpty(filtros.Periodo) || h.Periodo == filtros.Periodo)
                    .Where(h => !filtros.FechaInicio.HasValue || h.Fecha >= filtros.FechaInicio)
                    .Where(h => !filtros.FechaFin.HasValue || h.Fecha <= filtros.FechaFin)
                    .CountAsync();

                var totalActividades = query.Count();

                // Extract activity IDs to avoid LINQ translation issues
                var activityIds = query.Select(a => a.IdActividad).ToList();

                var totalAlumnosParticipantes = await _contextoBD.Asistencias
                    .Where(a => activityIds.Contains(a.IdActividad))
                    .Select(a => a.IdAlumno)
                    .Distinct()
                    .CountAsync();

                var promedioAsistencia = CalcularPromedioAsistencia(query); var estadisticasPorCarrera = await GenerarEstadisticasPorCarrera(filtros);
                var estadisticasPorModalidad = GenerarEstadisticasPorModalidad(query);
                var estadisticasPorPeriodo = GenerarEstadisticasPorPeriodo(query);

                var reporte = new ReporteEstadisticasDTO
                {
                    TotalHorasUniversitarias = totalHorasUniversitarias,
                    TotalActividades = totalActividades,
                    TotalAlumnosParticipantes = totalAlumnosParticipantes,
                    TotalCarrerasParticipantes = await _contextoBD.Alumnos.Select(a => a.Carrera).Distinct().CountAsync(),
                    PromedioActividadesPorHU = totalHorasUniversitarias > 0 ? (decimal)totalActividades / totalHorasUniversitarias : 0,
                    PromedioParticipantesPorActividad = totalActividades > 0 ? (decimal)totalAlumnosParticipantes / totalActividades : 0,
                    PromedioSemestreParticipantes = (decimal)await _contextoBD.Asistencias.Include(a => a.Alumno).AverageAsync(a => (double)a.Alumno.Semestre),
                    ModalidadMasPopular = "Presencial", // TODO: Calcular dinámicamente
                    CarreraMasParticipativa = "Ingeniería en Computación", // TODO: Calcular dinámicamente
                    PeriodoMasActivo = "2024-1", // TODO: Calcular dinámicamente
                    SemestreMasParticipativo = await _contextoBD.Asistencias.Include(a => a.Alumno)
                        .GroupBy(a => a.Alumno.Semestre)
                        .OrderByDescending(g => g.Count())
                        .Select(g => g.Key)
                        .FirstOrDefaultAsync(),
                    EstadisticasPorCarrera = estadisticasPorCarrera,
                    EstadisticasPorModalidad = estadisticasPorModalidad,
                    EstadisticasPorPeriodo = estadisticasPorPeriodo,
                    EstadisticasPorHoraUniversitaria = new List<EstadisticasPorHoraUniversitariaDTO>(), // TODO: Implementar
                    TendenciaParticipacion = new List<TendenciaParticipacionDTO>() // TODO: Implementar
                };

                return new ResultadoAcciones<ReporteEstadisticasDTO>
                {
                    Entidad = reporte,
                    Resultado = true,
                    Mensajes = { "Reporte de estadísticas generado exitosamente." }
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<ReporteEstadisticasDTO>
                {
                    Resultado = false,
                    Mensajes = { "Error al generar el reporte de estadísticas.", ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<List<ReporteAsistenciaDTO>>> GenerarReporteAsistencia(FiltrosReporteDTO filtros)
        {
            try
            {
                var actividades = await ObtenerQueryBase(filtros);

                var reportes = new List<ReporteAsistenciaDTO>();

                foreach (var actividad in actividades)
                {
                    var asistencias = await _contextoBD.Asistencias
                        .Include(a => a.Alumno)
                            .ThenInclude(al => al.Usuario)
                        .Where(a => a.IdActividad == actividad.IdActividad)
                        .ToListAsync();

                    var totalInscritos = asistencias.Count();
                    var totalAsistentes = asistencias.Count(); // En este modelo, si hay registro de asistencia, significa que asistió
                    var carrerasParticipantes = asistencias.Select(a => a.Alumno.Carrera).Distinct().Count();
                    var semestresParticipantes = asistencias.Select(a => a.Alumno.Semestre).Distinct().Count();
                    var promedioSemestreParticipantes = asistencias.Any() ? asistencias.Average(a => a.Alumno.Semestre) : 0;

                    var detalleAsistencia = asistencias.Select(a => new AsistenciaAlumnoDTO
                    {
                        Matricula = a.Alumno.Matricula,
                        NombreCompleto = a.Alumno.Usuario.Nombre,
                        Carrera = a.Alumno.Carrera,
                        Semestre = a.Alumno.Semestre,
                        Facultad = a.Alumno.Facultad,
                        Asistio = true // Si existe registro, asistió
                    }).ToList();

                    var reporte = new ReporteAsistenciaDTO
                    {
                        IdActividad = actividad.IdActividad,
                        NombreActividad = actividad.NombreActividad,
                        FechaActividad = actividad.HoraUniversitaria.Fecha,
                        Horario = actividad.Horario,
                        Modalidad = actividad.Modalidad,
                        LugarAsignado = actividad.LugarAsignado,
                        DocenteResponsable = actividad.Usuario?.Nombre ?? $"Docente ID: {actividad.IdUsuario}",
                        PeriodoHU = actividad.HoraUniversitaria.Periodo,
                        NombreHoraUniversitaria = actividad.HoraUniversitaria.Nombre,
                        TotalInscritos = totalInscritos,
                        TotalAsistentes = totalAsistentes,
                        CarrerasParticipantes = carrerasParticipantes,
                        SemestresParticipantes = semestresParticipantes,
                        PromedioSemestreParticipantes = (decimal)promedioSemestreParticipantes,
                        DetalleAsistencia = detalleAsistencia
                    };

                    reportes.Add(reporte);
                }

                return new ResultadoAcciones<List<ReporteAsistenciaDTO>>
                {
                    Entidad = reportes,
                    Resultado = true,
                    Mensajes = { "Reporte de asistencia generado exitosamente." }
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<List<ReporteAsistenciaDTO>>
                {
                    Resultado = false,
                    Mensajes = { "Error al generar el reporte de asistencia.", ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<List<ReporteActividadesDTO>>> GenerarReporteActividades(FiltrosReporteDTO filtros)
        {
            try
            {
                var actividades = await ObtenerQueryBase(filtros);

                var reportes = new List<ReporteActividadesDTO>();

                foreach (var actividad in actividades)
                {
                    var asistenciasActividad = await _contextoBD.Asistencias
                        .Include(a => a.Alumno)
                        .Where(a => a.IdActividad == actividad.IdActividad)
                        .ToListAsync();

                    var totalAsistencias = asistenciasActividad.Count();
                    var carrerasParticipantes = asistenciasActividad.Select(a => a.Alumno.Carrera).Distinct().Count();
                    var semestresParticipantes = asistenciasActividad.Select(a => a.Alumno.Semestre).Distinct().Count();
                    var promedioSemestreParticipantes = asistenciasActividad.Any() ? asistenciasActividad.Average(a => a.Alumno.Semestre) : 0;
                    var nombresCarrerasParticipantes = asistenciasActividad.Select(a => a.Alumno.Carrera).Distinct().ToList();
                    var listaSemestresParticipantes = asistenciasActividad.Select(a => a.Alumno.Semestre).Distinct().ToList();
                    var carreraMasParticipativa = nombresCarrerasParticipantes.FirstOrDefault() ?? "N/A";
                    var semestreMasParticipativo = listaSemestresParticipantes.FirstOrDefault();

                    var reporte = new ReporteActividadesDTO
                    {
                        IdActividad = actividad.IdActividad,
                        NombreActividad = actividad.NombreActividad,
                        DatosPonente = actividad.DatosPonente,
                        FechaActividad = actividad.HoraUniversitaria.Fecha,
                        Horario = actividad.Horario,
                        Modalidad = actividad.Modalidad,
                        LugarAsignado = actividad.LugarAsignado,
                        DocenteResponsable = actividad.Usuario?.Nombre ?? $"Docente ID: {actividad.IdUsuario}",
                        PeriodoHU = actividad.HoraUniversitaria.Periodo,
                        NombreHoraUniversitaria = actividad.HoraUniversitaria.Nombre,
                        TotalInscritos = totalAsistencias,
                        TotalAsistentes = totalAsistencias,
                        CarrerasParticipantes = carrerasParticipantes,
                        SemestresParticipantes = semestresParticipantes,
                        PromedioSemestreParticipantes = (decimal)promedioSemestreParticipantes,
                        NombresCarrerasParticipantes = nombresCarrerasParticipantes,
                        ListaSemestresParticipantes = listaSemestresParticipantes,
                        CarreraMasParticipativa = carreraMasParticipativa,
                        SemestreMasParticipativo = semestreMasParticipativo
                    };

                    reportes.Add(reporte);
                }

                return new ResultadoAcciones<List<ReporteActividadesDTO>>
                {
                    Entidad = reportes,
                    Resultado = true,
                    Mensajes = { "Reporte de actividades generado exitosamente." }
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<List<ReporteActividadesDTO>>
                {
                    Resultado = false,
                    Mensajes = { "Error al generar el reporte de actividades.", ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<ReporteCompletoDTO>> GenerarReporteCompleto(FiltrosReporteDTO filtros)
        {
            try
            {
                var estadisticas = await GenerarReporteEstadisticas(filtros);
                var asistencia = await GenerarReporteAsistencia(filtros);
                var actividades = await GenerarReporteActividades(filtros);

                if (!estadisticas.Resultado || !asistencia.Resultado || !actividades.Resultado)
                {
                    var mensajes = new List<string>();
                    mensajes.AddRange(estadisticas.Mensajes);
                    mensajes.AddRange(asistencia.Mensajes);
                    mensajes.AddRange(actividades.Mensajes);

                    return new ResultadoAcciones<ReporteCompletoDTO>
                    {
                        Resultado = false,
                        Mensajes = mensajes
                    };
                }
                var reporteCompleto = new ReporteCompletoDTO
                {
                    ResumenGeneral = new ResumenGeneralDTO
                    {
                        FechaGeneracion = DateTime.Now,
                        FiltrosAplicados = filtros,
                        TotalRegistros = actividades.Entidad?.Count ?? 0,
                        TipoReporte = "Reporte Completo",
                        GeneradoPor = "Sistema SGHU"
                    },
                    Estadisticas = estadisticas.Entidad,
                    ReportesAsistencia = asistencia.Entidad ?? new List<ReporteAsistenciaDTO>(),
                    ReportesActividades = actividades.Entidad ?? new List<ReporteActividadesDTO>()
                };

                return new ResultadoAcciones<ReporteCompletoDTO>
                {
                    Entidad = reporteCompleto,
                    Resultado = true,
                    Mensajes = { "Reporte completo generado exitosamente." }
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<ReporteCompletoDTO>
                {
                    Resultado = false,
                    Mensajes = { "Error al generar el reporte completo.", ex.Message }
                };
            }
        }

        // Métodos auxiliares para obtener datos para filtros
        public async Task<List<string>> ObtenerCarrerasDisponibles()
        {
            return await _contextoBD.Alumnos
                .Select(a => a.Carrera)
                .Distinct()
                .Where(c => !string.IsNullOrEmpty(c))
                .OrderBy(c => c)
                .ToListAsync();
        }
        public async Task<List<string>> ObtenerModalidadesDisponibles()
        {
            return await _contextoBD.Actividades
                .Select(a => a.Modalidad)
                .Distinct()
                .Where(m => !string.IsNullOrEmpty(m))
                .OrderBy(m => m)
                .ToListAsync();
        }

        public async Task<List<string>> ObtenerPeriodosDisponibles()
        {
            return await _contextoBD.HoraUniversitaria
                .Select(h => h.Periodo)
                .Distinct()
                .Where(p => !string.IsNullOrEmpty(p))
                .OrderBy(p => p)
                .ToListAsync();
        }

        public async Task<List<string>> ObtenerFacultadesDisponibles()
        {
            return await _contextoBD.Alumnos
                .Select(a => a.Facultad)
                .Distinct()
                .Where(f => !string.IsNullOrEmpty(f))
                .OrderBy(f => f)
                .ToListAsync();
        }

        public async Task<List<int>> ObtenerSemestresDisponibles()
        {
            return await _contextoBD.Alumnos
                .Select(a => a.Semestre)
                .Distinct()
                .OrderBy(s => s)
                .ToListAsync();
        }

        public async Task<bool> ValidarDisponibilidadDatos(FiltrosReporteDTO filtros)
        {
            var query = await ObtenerQueryBase(filtros);
            return query.Any();
        }

        // Métodos privados auxiliares
        private async Task<List<E_Actividad>> ObtenerQueryBase(FiltrosReporteDTO filtros)
        {
            var query = _contextoBD.Actividades
                .Include(a => a.HoraUniversitaria)
                .Include(a => a.Asistencias)
                .ThenInclude(ast => ast.Alumno)
                .Include(a => a.Usuario)
                .AsQueryable();

            // Aplicar filtros
            if (!string.IsNullOrEmpty(filtros.Periodo))
            {
                query = query.Where(a => a.HoraUniversitaria.Periodo == filtros.Periodo);
            }

            if (!string.IsNullOrEmpty(filtros.Modalidad))
            {
                query = query.Where(a => a.Modalidad == filtros.Modalidad);
            }

            if (filtros.FechaInicio.HasValue)
            {
                query = query.Where(a => a.HoraUniversitaria.Fecha >= filtros.FechaInicio.Value);
            }

            if (filtros.FechaFin.HasValue)
            {
                query = query.Where(a => a.HoraUniversitaria.Fecha <= filtros.FechaFin.Value);
            }

            if (!string.IsNullOrEmpty(filtros.Carrera))
            {
                query = query.Where(a => a.Asistencias.Any(ast => ast.Alumno.Carrera == filtros.Carrera));
            }

            if (filtros.Semestre.HasValue)
            {
                query = query.Where(a => a.Asistencias.Any(ast => ast.Alumno.Semestre == filtros.Semestre.Value));
            }

            if (!string.IsNullOrEmpty(filtros.Facultad))
            {
                query = query.Where(a => a.Asistencias.Any(ast => ast.Alumno.Facultad == filtros.Facultad));
            }

            return await query.ToListAsync();
        }
        private decimal CalcularPromedioAsistencia(List<E_Actividad> actividades)
        {
            if (!actividades.Any()) return 0;

            var totalPorcentajes = 0m;
            var actividadesConAsistencia = 0;

            foreach (var actividad in actividades)
            {
                var totalInscritos = actividad.Asistencias.Count();
                if (totalInscritos > 0)
                {
                    totalPorcentajes += 100; // Si hay registro de asistencia, asumimos 100% de asistencia
                    actividadesConAsistencia++;
                }
            }

            return actividadesConAsistencia > 0 ? totalPorcentajes / actividadesConAsistencia : 0;
        }

        private async Task<List<EstadisticasPorCarreraDTO>> GenerarEstadisticasPorCarrera(FiltrosReporteDTO filtros)
        {
            var carreras = await _contextoBD.Alumnos
                .Where(a => string.IsNullOrEmpty(filtros.Carrera) || a.Carrera == filtros.Carrera)
                .Where(a => !filtros.Semestre.HasValue || a.Semestre == filtros.Semestre.Value)
                .Where(a => string.IsNullOrEmpty(filtros.Facultad) || a.Facultad == filtros.Facultad)
                .GroupBy(a => a.Carrera)
                .Select(g => new EstadisticasPorCarreraDTO
                {
                    NombreCarrera = g.Key,
                    AliasCarrera = g.Key, // Podría mejorarse obteniendo el alias real
                    TotalEstudiantes = g.Count(),
                    EstudiantesParticipantes = g.Count(a => a.Asistencias.Any()),
                    PorcentajeParticipacion = g.Count() > 0 ? (decimal)g.Count(a => a.Asistencias.Any()) / g.Count() * 100 : 0,
                    TotalInscripciones = g.SelectMany(a => a.Asistencias).Count(),
                    PromedioInscripcionesPorEstudiante = g.Count() > 0 ? (decimal)g.SelectMany(a => a.Asistencias).Count() / g.Count() : 0,
                    PromedioSemestreParticipantes = g.Where(a => a.Asistencias.Any()).Any() ?
                        (decimal)g.Where(a => a.Asistencias.Any()).Average(a => a.Semestre) : 0
                })
                .ToListAsync();

            return carreras;
        }
        private List<EstadisticasPorModalidadDTO> GenerarEstadisticasPorModalidad(List<E_Actividad> actividades)
        {
            var modalidades = actividades
                .GroupBy(a => a.Modalidad)
                .Select(g => new EstadisticasPorModalidadDTO
                {
                    Modalidad = g.Key,
                    TotalActividades = g.Count(),
                    TotalParticipantes = g.SelectMany(a => a.Asistencias).Count(),
                    CarrerasDiversas = g.SelectMany(a => a.Asistencias).Select(ast => ast.Alumno.Carrera).Distinct().Count(),
                    PromedioParticipantesPorActividad = g.Count() > 0 ? (decimal)g.SelectMany(a => a.Asistencias).Count() / g.Count() : 0,
                    PorcentajeDelTotal = 0, // Se calculará después
                    PromedioSemestreParticipantes = g.SelectMany(a => a.Asistencias).Any() ?
                        (decimal)g.SelectMany(a => a.Asistencias).Average(ast => ast.Alumno.Semestre) : 0,
                    CarrerasMasParticipativas = g.SelectMany(a => a.Asistencias).Select(ast => ast.Alumno.Carrera).Distinct().Take(3).ToList()
                })
                .ToList();

            return modalidades;
        }

        private List<EstadisticasPorPeriodoDTO> GenerarEstadisticasPorPeriodo(List<E_Actividad> actividades)
        {
            var periodos = actividades
                .GroupBy(a => a.HoraUniversitaria.Periodo)
                .Select(g => new EstadisticasPorPeriodoDTO
                {
                    Periodo = g.Key,
                    TotalHorasUniversitarias = g.Select(a => a.IdHoraUniversitaria).Distinct().Count(),
                    TotalActividades = g.Count(),
                    TotalParticipantes = g.SelectMany(a => a.Asistencias).Count(),
                    CarrerasDiversas = g.SelectMany(a => a.Asistencias).Select(ast => ast.Alumno.Carrera).Distinct().Count(),
                    PromedioActividadesPorHU = g.Select(a => a.IdHoraUniversitaria).Distinct().Count() > 0 ?
                        (decimal)g.Count() / g.Select(a => a.IdHoraUniversitaria).Distinct().Count() : 0,
                    PromedioSemestreParticipantes = g.SelectMany(a => a.Asistencias).Any() ?
                        (decimal)g.SelectMany(a => a.Asistencias).Average(ast => ast.Alumno.Semestre) : 0,
                    ModalidadMasUsada = g.GroupBy(a => a.Modalidad).OrderByDescending(mg => mg.Count()).FirstOrDefault()?.Key ?? "N/A",
                    FechaPrimeraActividad = g.Min(a => a.HoraUniversitaria.Fecha),
                    FechaUltimaActividad = g.Max(a => a.HoraUniversitaria.Fecha)
                })
                .ToList();

            return periodos;
        }
    }
}