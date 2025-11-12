using ClosedXML.Excel;
using Entidades.DTO.Reportes;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Negocios.Repositorios.Reportes
{
    public class ExportacionReportesNegocios
    {
        public byte[] ExportarReporteAExcel(ReporteCompletoDTO reporte, string tipoReporte)
        {
            using (var workbook = new XLWorkbook())
            {
                // Create worksheets based on the report type requested
                switch (tipoReporte)
                {
                    case "Estadísticas":
                        if (reporte.Estadisticas != null)
                            CrearHojaEstadisticas(workbook, reporte.Estadisticas, reporte.ResumenGeneral);
                        break;
                    case "Asistencia":
                        if (reporte.ReportesAsistencia.Any())
                            CrearHojaAsistencia(workbook, reporte.ReportesAsistencia, reporte.ResumenGeneral);
                        break;
                    case "Actividades":
                        if (reporte.ReportesActividades.Any())
                            CrearHojaActividades(workbook, reporte.ReportesActividades, reporte.ResumenGeneral);
                        break;
                    case "Reporte Completo":
                        // Crear hoja de resumen general
                        CrearHojaResumenCompleto(workbook, reporte);

                        if (reporte.Estadisticas != null)
                            CrearHojaEstadisticas(workbook, reporte.Estadisticas, reporte.ResumenGeneral);
                        if (reporte.ReportesAsistencia.Any())
                            CrearHojaAsistencia(workbook, reporte.ReportesAsistencia, reporte.ResumenGeneral);
                        if (reporte.ReportesActividades.Any())
                            CrearHojaActividades(workbook, reporte.ReportesActividades, reporte.ResumenGeneral);
                        break;
                }

                if (workbook.Worksheets.Count == 0)
                {
                    var summarySheet = workbook.Worksheets.Add("Resumen");
                    summarySheet.Cell("A1").Value = "No hay datos detallados para exportar para el tipo de reporte seleccionado.";
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
        private void CrearHojaEstadisticas(XLWorkbook workbook, ReporteEstadisticasDTO estadisticas, ResumenGeneralDTO resumen)
        {
            var worksheet = workbook.Worksheets.Add("Estadísticas");
            int currentRow = 1;

            // Título principal
            worksheet.Cell(currentRow, 1).Value = "Estadísticas Generales";
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, 1).Style.Font.FontSize = 14;
            worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
            currentRow++;

            // Información del reporte
            worksheet.Cell(currentRow, 1).Value = "Fecha de generación:";
            worksheet.Cell(currentRow, 2).Value = resumen.FechaGeneracion.ToString("dd/MM/yyyy HH:mm");
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Tipo de reporte:";
            worksheet.Cell(currentRow, 2).Value = resumen.TipoReporte;
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            currentRow += 2;

            // Estadísticas generales
            worksheet.Cell(currentRow, 1).Value = "Total Horas Universitarias";
            worksheet.Cell(currentRow, 2).Value = estadisticas.TotalHorasUniversitarias;
            currentRow++;
            worksheet.Cell(currentRow, 1).Value = "Total Actividades";
            worksheet.Cell(currentRow, 2).Value = estadisticas.TotalActividades;
            currentRow++;
            worksheet.Cell(currentRow, 1).Value = "Total Alumnos Participantes";
            worksheet.Cell(currentRow, 2).Value = estadisticas.TotalAlumnosParticipantes;
            currentRow++;
            worksheet.Cell(currentRow, 1).Value = "Total Carreras Participantes";
            worksheet.Cell(currentRow, 2).Value = estadisticas.TotalCarrerasParticipantes;
            currentRow++;
            worksheet.Cell(currentRow, 1).Value = "Promedio Actividades por HU";
            worksheet.Cell(currentRow, 2).Value = $"{estadisticas.PromedioActividadesPorHU:F2}";
            currentRow++;
            worksheet.Cell(currentRow, 1).Value = "Promedio Participantes por Actividad";
            worksheet.Cell(currentRow, 2).Value = $"{estadisticas.PromedioParticipantesPorActividad:F2}";
            currentRow++;
            worksheet.Cell(currentRow, 1).Value = "Modalidad Más Popular";
            worksheet.Cell(currentRow, 2).Value = estadisticas.ModalidadMasPopular;
            currentRow += 2;

            // Estadísticas por Carrera
            if (estadisticas.EstadisticasPorCarrera.Any())
            {
                worksheet.Cell(currentRow, 1).Value = "Estadísticas por Carrera";
                worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                worksheet.Cell(currentRow, 1).Style.Font.FontSize = 12;
                currentRow++;

                // Headers
                worksheet.Cell(currentRow, 1).Value = "NombreCarrera";
                worksheet.Cell(currentRow, 2).Value = "AliasCarrera";
                worksheet.Cell(currentRow, 3).Value = "TotalEstudiantes";
                worksheet.Cell(currentRow, 4).Value = "EstudiantesParticipantes";
                worksheet.Cell(currentRow, 5).Value = "PorcentajeParticipacion";
                worksheet.Cell(currentRow, 6).Value = "TotalInscripciones";
                worksheet.Cell(currentRow, 7).Value = "PromedioInscripcionesPorEstudiante";

                var headerRange = worksheet.Range(currentRow, 1, currentRow, 7);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                currentRow++;

                // Datos
                foreach (var carrera in estadisticas.EstadisticasPorCarrera)
                {
                    worksheet.Cell(currentRow, 1).Value = carrera.NombreCarrera;
                    worksheet.Cell(currentRow, 2).Value = carrera.AliasCarrera;
                    worksheet.Cell(currentRow, 3).Value = carrera.TotalEstudiantes;
                    worksheet.Cell(currentRow, 4).Value = carrera.EstudiantesParticipantes;
                    worksheet.Cell(currentRow, 5).Value = $"{carrera.PorcentajeParticipacion:F1}%";
                    worksheet.Cell(currentRow, 6).Value = carrera.TotalInscripciones;
                    worksheet.Cell(currentRow, 7).Value = $"{carrera.PromedioInscripcionesPorEstudiante:F2}";
                    currentRow++;
                }
                currentRow++;
            }

            // Estadísticas por Modalidad
            if (estadisticas.EstadisticasPorModalidad.Any())
            {
                worksheet.Cell(currentRow, 1).Value = "Estadísticas por Modalidad";
                worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                worksheet.Cell(currentRow, 1).Style.Font.FontSize = 12;
                currentRow++;

                // Headers
                worksheet.Cell(currentRow, 1).Value = "Modalidad";
                worksheet.Cell(currentRow, 2).Value = "TotalActividades";
                worksheet.Cell(currentRow, 3).Value = "TotalParticipantes";
                worksheet.Cell(currentRow, 4).Value = "CarrerasDiversas";
                worksheet.Cell(currentRow, 5).Value = "PromedioParticipantesPorActividad";
                worksheet.Cell(currentRow, 6).Value = "PorcentajeDelTotal";

                var headerRange = worksheet.Range(currentRow, 1, currentRow, 6);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                currentRow++;

                // Datos
                foreach (var modalidad in estadisticas.EstadisticasPorModalidad)
                {
                    worksheet.Cell(currentRow, 1).Value = modalidad.Modalidad;
                    worksheet.Cell(currentRow, 2).Value = modalidad.TotalActividades;
                    worksheet.Cell(currentRow, 3).Value = modalidad.TotalParticipantes;
                    worksheet.Cell(currentRow, 4).Value = modalidad.CarrerasDiversas;
                    worksheet.Cell(currentRow, 5).Value = $"{modalidad.PromedioParticipantesPorActividad:F2}";
                    worksheet.Cell(currentRow, 6).Value = $"{modalidad.PorcentajeDelTotal:F1}%";
                    currentRow++;
                }
                currentRow++;
            }

            // Estadísticas por Periodo
            if (estadisticas.EstadisticasPorPeriodo.Any())
            {
                worksheet.Cell(currentRow, 1).Value = "Estadísticas por Periodo";
                worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                worksheet.Cell(currentRow, 1).Style.Font.FontSize = 12;
                currentRow++;

                // Headers
                worksheet.Cell(currentRow, 1).Value = "Periodo";
                worksheet.Cell(currentRow, 2).Value = "TotalHorasUniversitarias";
                worksheet.Cell(currentRow, 3).Value = "TotalActividades";
                worksheet.Cell(currentRow, 4).Value = "TotalParticipantes";
                worksheet.Cell(currentRow, 5).Value = "CarrerasDiversas";
                worksheet.Cell(currentRow, 6).Value = "PromedioActividadesPorHU";
                worksheet.Cell(currentRow, 7).Value = "ModalidadMasUsada";

                var headerRange = worksheet.Range(currentRow, 1, currentRow, 7);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                currentRow++;

                // Datos
                foreach (var periodo in estadisticas.EstadisticasPorPeriodo)
                {
                    worksheet.Cell(currentRow, 1).Value = periodo.Periodo;
                    worksheet.Cell(currentRow, 2).Value = periodo.TotalHorasUniversitarias;
                    worksheet.Cell(currentRow, 3).Value = periodo.TotalActividades;
                    worksheet.Cell(currentRow, 4).Value = periodo.TotalParticipantes;
                    worksheet.Cell(currentRow, 5).Value = periodo.CarrerasDiversas;
                    worksheet.Cell(currentRow, 6).Value = $"{periodo.PromedioActividadesPorHU:F2}";
                    worksheet.Cell(currentRow, 7).Value = periodo.ModalidadMasUsada;
                    currentRow++;
                }
            }

            worksheet.Columns().AdjustToContents();
        }
        private void CrearHojaAsistencia(XLWorkbook workbook, List<ReporteAsistenciaDTO> asistencia, ResumenGeneralDTO resumen)
        {
            var worksheet = workbook.Worksheets.Add("Asistencia");
            int currentRow = 1;

            // Título principal
            worksheet.Cell(currentRow, 1).Value = "REPORTE DE PARTICIPACIÓN - HORAS UNIVERSITARIAS";
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, 1).Style.Font.FontSize = 16;
            worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = XLColor.Green;
            worksheet.Cell(currentRow, 1).Style.Font.FontColor = XLColor.White;
            currentRow += 2;

            // Información del reporte
            worksheet.Cell(currentRow, 1).Value = "Fecha de generación:";
            worksheet.Cell(currentRow, 2).Value = resumen.FechaGeneracion.ToString("dd/MM/yyyy HH:mm");
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Tipo de reporte:";
            worksheet.Cell(currentRow, 2).Value = resumen.TipoReporte;
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            currentRow += 2;

            // Resumen General
            worksheet.Cell(currentRow, 1).Value = "RESUMEN GENERAL";
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, 1).Style.Font.FontSize = 14;
            worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
            currentRow++;

            var totalActividades = asistencia.Count;
            var totalInscritos = asistencia.Sum(r => r.TotalInscritos);
            var totalAsistentes = asistencia.Sum(r => r.TotalAsistentes);
            var carrerasDiversas = asistencia.Sum(r => r.CarrerasParticipantes);
            var promedioSemestre = asistencia.Any() ? asistencia.Average(r => r.PromedioSemestreParticipantes) : 0;

            worksheet.Cell(currentRow, 1).Value = "Actividades Totales";
            worksheet.Cell(currentRow, 2).Value = totalActividades;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Total Inscripciones";
            worksheet.Cell(currentRow, 2).Value = totalInscritos;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Total Participantes";
            worksheet.Cell(currentRow, 2).Value = totalAsistentes;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Carreras Diversas";
            worksheet.Cell(currentRow, 2).Value = carrerasDiversas;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Promedio Semestre";
            worksheet.Cell(currentRow, 2).Value = $"{promedioSemestre:F1}";
            currentRow += 2;

            // Detalle de Participación por Actividad
            worksheet.Cell(currentRow, 1).Value = "DETALLE DE PARTICIPACIÓN POR ACTIVIDAD";
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, 1).Style.Font.FontSize = 14;
            worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
            currentRow++;

            // Headers
            worksheet.Cell(currentRow, 1).Value = "Actividad";
            worksheet.Cell(currentRow, 2).Value = "Fecha";
            worksheet.Cell(currentRow, 3).Value = "Horario";
            worksheet.Cell(currentRow, 4).Value = "Modalidad";
            worksheet.Cell(currentRow, 5).Value = "Lugar";
            worksheet.Cell(currentRow, 6).Value = "Docente";
            worksheet.Cell(currentRow, 7).Value = "Inscritos";
            worksheet.Cell(currentRow, 8).Value = "Participantes";
            worksheet.Cell(currentRow, 9).Value = "Carreras Diversas";
            worksheet.Cell(currentRow, 10).Value = "Semestres Diversos";
            worksheet.Cell(currentRow, 11).Value = "Promedio Semestre";

            var headerRange = worksheet.Range(currentRow, 1, currentRow, 11);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.DarkGray;
            headerRange.Style.Font.FontColor = XLColor.White;
            currentRow++;

            // Datos
            foreach (var reporte in asistencia)
            {
                worksheet.Cell(currentRow, 1).Value = reporte.NombreActividad;
                worksheet.Cell(currentRow, 2).Value = reporte.FechaActividad.ToString("dd/MM/yyyy");
                worksheet.Cell(currentRow, 3).Value = reporte.Horario;
                worksheet.Cell(currentRow, 4).Value = reporte.Modalidad;
                worksheet.Cell(currentRow, 5).Value = reporte.LugarAsignado;
                worksheet.Cell(currentRow, 6).Value = reporte.DocenteResponsable;
                worksheet.Cell(currentRow, 7).Value = reporte.TotalInscritos;
                worksheet.Cell(currentRow, 8).Value = reporte.TotalAsistentes;
                worksheet.Cell(currentRow, 9).Value = reporte.CarrerasParticipantes;
                worksheet.Cell(currentRow, 10).Value = reporte.SemestresParticipantes;
                worksheet.Cell(currentRow, 11).Value = $"{reporte.PromedioSemestreParticipantes:F1}";

                // Color según diversidad de carreras
                var rowRange = worksheet.Range(currentRow, 1, currentRow, 11);
                if (reporte.CarrerasParticipantes >= 5)
                {
                    rowRange.Style.Fill.BackgroundColor = XLColor.LightGreen;
                }
                else if (reporte.CarrerasParticipantes >= 3)
                {
                    rowRange.Style.Fill.BackgroundColor = XLColor.Yellow;
                }
                else
                {
                    rowRange.Style.Fill.BackgroundColor = XLColor.LightCoral;
                }

                currentRow++;
            }

            worksheet.Columns().AdjustToContents();
        }
        private void CrearHojaActividades(XLWorkbook workbook, List<ReporteActividadesDTO> actividades, ResumenGeneralDTO resumen)
        {
            var worksheet = workbook.Worksheets.Add("Actividades");
            int currentRow = 1;

            // Título principal
            worksheet.Cell(currentRow, 1).Value = "REPORTE DE ACTIVIDADES - HORAS UNIVERSITARIAS";
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, 1).Style.Font.FontSize = 16;
            worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = XLColor.Blue;
            worksheet.Cell(currentRow, 1).Style.Font.FontColor = XLColor.White;
            currentRow += 2;

            // Información del reporte
            worksheet.Cell(currentRow, 1).Value = "Fecha de generación:";
            worksheet.Cell(currentRow, 2).Value = resumen.FechaGeneracion.ToString("dd/MM/yyyy HH:mm");
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Tipo de reporte:";
            worksheet.Cell(currentRow, 2).Value = resumen.TipoReporte;
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            currentRow += 2;

            // Estadísticas Rápidas
            worksheet.Cell(currentRow, 1).Value = "ESTADÍSTICAS RÁPIDAS";
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, 1).Style.Font.FontSize = 14;
            worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
            currentRow++;

            var totalActividades = actividades.Count;
            var totalInscritos = actividades.Sum(r => r.TotalInscritos);
            var totalAsistentes = actividades.Sum(r => r.TotalAsistentes);
            var carrerasDiversas = actividades.Sum(r => r.CarrerasParticipantes);
            var promedioSemestre = actividades.Any() ? actividades.Average(r => r.PromedioSemestreParticipantes) : 0;
            var lugaresUnicos = actividades.Select(r => r.LugarAsignado).Distinct().Count();
            var docentesUnicos = actividades.Select(r => r.DocenteResponsable).Distinct().Count();

            worksheet.Cell(currentRow, 1).Value = "Actividades";
            worksheet.Cell(currentRow, 2).Value = totalActividades;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Total Inscritos";
            worksheet.Cell(currentRow, 2).Value = totalInscritos;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Total Participantes";
            worksheet.Cell(currentRow, 2).Value = totalAsistentes;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Carreras Diversas";
            worksheet.Cell(currentRow, 2).Value = carrerasDiversas;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Promedio Semestre";
            worksheet.Cell(currentRow, 2).Value = $"{promedioSemestre:F1}";
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Lugares Únicos";
            worksheet.Cell(currentRow, 2).Value = lugaresUnicos;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Docentes";
            worksheet.Cell(currentRow, 2).Value = docentesUnicos;
            currentRow += 2;

            // Detalle de Actividades
            worksheet.Cell(currentRow, 1).Value = "DETALLE DE ACTIVIDADES";
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, 1).Style.Font.FontSize = 14;
            worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
            currentRow++;

            // Headers
            worksheet.Cell(currentRow, 1).Value = "Actividad";
            worksheet.Cell(currentRow, 2).Value = "Ponente";
            worksheet.Cell(currentRow, 3).Value = "Fecha";
            worksheet.Cell(currentRow, 4).Value = "Horario";
            worksheet.Cell(currentRow, 5).Value = "Modalidad";
            worksheet.Cell(currentRow, 6).Value = "Lugar";
            worksheet.Cell(currentRow, 7).Value = "Docente";
            worksheet.Cell(currentRow, 8).Value = "Período";
            worksheet.Cell(currentRow, 9).Value = "Inscritos";
            worksheet.Cell(currentRow, 10).Value = "Participantes";
            worksheet.Cell(currentRow, 11).Value = "Carreras Diversas";
            worksheet.Cell(currentRow, 12).Value = "Semestres Diversos";
            worksheet.Cell(currentRow, 13).Value = "Promedio Semestre";
            worksheet.Cell(currentRow, 14).Value = "Carrera Más Participativa";

            var headerRange = worksheet.Range(currentRow, 1, currentRow, 14);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.DarkGray;
            headerRange.Style.Font.FontColor = XLColor.White;
            currentRow++;

            // Datos
            foreach (var actividad in actividades)
            {
                worksheet.Cell(currentRow, 1).Value = actividad.NombreActividad;
                worksheet.Cell(currentRow, 2).Value = actividad.DatosPonente;
                worksheet.Cell(currentRow, 3).Value = actividad.FechaActividad.ToString("dd/MM/yyyy");
                worksheet.Cell(currentRow, 4).Value = actividad.Horario;
                worksheet.Cell(currentRow, 5).Value = actividad.Modalidad;
                worksheet.Cell(currentRow, 6).Value = actividad.LugarAsignado;
                worksheet.Cell(currentRow, 7).Value = actividad.DocenteResponsable;
                worksheet.Cell(currentRow, 8).Value = actividad.PeriodoHU;
                worksheet.Cell(currentRow, 9).Value = actividad.TotalInscritos;
                worksheet.Cell(currentRow, 10).Value = actividad.TotalAsistentes;
                worksheet.Cell(currentRow, 11).Value = actividad.CarrerasParticipantes;
                worksheet.Cell(currentRow, 12).Value = actividad.SemestresParticipantes;
                worksheet.Cell(currentRow, 13).Value = $"{actividad.PromedioSemestreParticipantes:F1}";
                worksheet.Cell(currentRow, 14).Value = actividad.CarreraMasParticipativa;

                // Color según diversidad de carreras
                var rowRange = worksheet.Range(currentRow, 1, currentRow, 14);
                if (actividad.CarrerasParticipantes >= 5)
                {
                    rowRange.Style.Fill.BackgroundColor = XLColor.LightGreen;
                }
                else if (actividad.CarrerasParticipantes >= 3)
                {
                    rowRange.Style.Fill.BackgroundColor = XLColor.Yellow;
                }
                else
                {
                    rowRange.Style.Fill.BackgroundColor = XLColor.LightCoral;
                }

                currentRow++;
            }

            worksheet.Columns().AdjustToContents();
        }

        private void CrearHojaResumenCompleto(XLWorkbook workbook, ReporteCompletoDTO reporte)
        {
            var worksheet = workbook.Worksheets.Add("Resumen Completo");
            int currentRow = 1;

            // Título principal
            worksheet.Cell(currentRow, 1).Value = "REPORTE COMPLETO - HORAS UNIVERSITARIAS";
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, 1).Style.Font.FontSize = 16;
            worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = XLColor.DarkBlue;
            worksheet.Cell(currentRow, 1).Style.Font.FontColor = XLColor.White;
            currentRow += 2;

            // Información del reporte
            worksheet.Cell(currentRow, 1).Value = "Información del Reporte";
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, 1).Style.Font.FontSize = 14;
            worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = XLColor.LightGray;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Fecha de generación:";
            worksheet.Cell(currentRow, 2).Value = reporte.ResumenGeneral.FechaGeneracion.ToString("dd/MM/yyyy HH:mm");
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Tipo de reporte:";
            worksheet.Cell(currentRow, 2).Value = reporte.ResumenGeneral.TipoReporte;
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = "Total de registros:";
            worksheet.Cell(currentRow, 2).Value = reporte.ResumenGeneral.TotalRegistros;
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            currentRow += 2;

            // Resumen de contenido
            worksheet.Cell(currentRow, 1).Value = "Contenido del Reporte";
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, 1).Style.Font.FontSize = 14;
            worksheet.Cell(currentRow, 1).Style.Fill.BackgroundColor = XLColor.LightGray;
            currentRow++;

            if (reporte.Estadisticas != null)
            {
                worksheet.Cell(currentRow, 1).Value = "✓ Estadísticas Generales";
                worksheet.Cell(currentRow, 2).Value = "Ver hoja 'Estadísticas'";
                currentRow++;
            }

            if (reporte.ReportesAsistencia?.Any() == true)
            {
                worksheet.Cell(currentRow, 1).Value = "✓ Reporte de Asistencia";
                worksheet.Cell(currentRow, 2).Value = $"{reporte.ReportesAsistencia.Count} actividades - Ver hoja 'Asistencia'";
                currentRow++;
            }

            if (reporte.ReportesActividades?.Any() == true)
            {
                worksheet.Cell(currentRow, 1).Value = "✓ Reporte de Actividades";
                worksheet.Cell(currentRow, 2).Value = $"{reporte.ReportesActividades.Count} actividades - Ver hoja 'Actividades'";
                currentRow++;
            }

            worksheet.Columns().AdjustToContents();
        }
    }
}