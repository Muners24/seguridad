using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using Entidades.DTO.Reportes;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace Servicios.Repositorios.Reportes
{
    public class ExportacionServicios
    {
        static ExportacionServicios()
        {
            // Esta línea es necesaria para usar EPPlus sin licencia comercial
            ExcelPackage.License.SetNonCommercialOrganization("SGHU Universidad");
        }

        public ExportacionServicios()
        {
            // Constructor por defecto
        }

        public async Task<byte[]> ExportarEstadisticasAExcel(ReporteEstadisticasDTO estadisticas, FiltrosReporteDTO filtros)
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Estadísticas");

            int filaActual = 1;

            // Título principal
            worksheet.Cells[filaActual, 1].Value = "REPORTE DE ESTADÍSTICAS - HORAS UNIVERSITARIAS";
            worksheet.Cells[filaActual, 1, filaActual, 6].Merge = true;
            worksheet.Cells[filaActual, 1].Style.Font.Size = 16;
            worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
            worksheet.Cells[filaActual, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells[filaActual, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[filaActual, 1].Style.Fill.BackgroundColor.SetColor(Color.DarkBlue);
            worksheet.Cells[filaActual, 1].Style.Font.Color.SetColor(Color.White);
            filaActual += 2;

            // Información del reporte
            worksheet.Cells[filaActual, 1].Value = "Fecha de generación:";
            worksheet.Cells[filaActual, 2].Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
            filaActual++;

            if (!string.IsNullOrEmpty(filtros.Periodo))
            {
                worksheet.Cells[filaActual, 1].Value = "Período:";
                worksheet.Cells[filaActual, 2].Value = filtros.Periodo;
                worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
                filaActual++;
            }

            if (!string.IsNullOrEmpty(filtros.Carrera))
            {
                worksheet.Cells[filaActual, 1].Value = "Carrera:";
                worksheet.Cells[filaActual, 2].Value = filtros.Carrera;
                worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
                filaActual++;
            }

            filaActual++;

            // Estadísticas generales
            worksheet.Cells[filaActual, 1].Value = "ESTADÍSTICAS GENERALES";
            worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
            worksheet.Cells[filaActual, 1].Style.Font.Size = 14;
            worksheet.Cells[filaActual, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[filaActual, 1].Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Total Horas Universitarias";
            worksheet.Cells[filaActual, 2].Value = estadisticas.TotalHorasUniversitarias;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Total Actividades";
            worksheet.Cells[filaActual, 2].Value = estadisticas.TotalActividades;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Total Alumnos Participantes";
            worksheet.Cells[filaActual, 2].Value = estadisticas.TotalAlumnosParticipantes;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Total Carreras Participantes";
            worksheet.Cells[filaActual, 2].Value = estadisticas.TotalCarrerasParticipantes;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Promedio Actividades por HU";
            worksheet.Cells[filaActual, 2].Value = $"{estadisticas.PromedioActividadesPorHU:F2}";
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Promedio Participantes por Actividad";
            worksheet.Cells[filaActual, 2].Value = $"{estadisticas.PromedioParticipantesPorActividad:F2}";
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Promedio Semestre Participantes";
            worksheet.Cells[filaActual, 2].Value = $"{estadisticas.PromedioSemestreParticipantes:F1}";
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Modalidad Más Popular";
            worksheet.Cells[filaActual, 2].Value = estadisticas.ModalidadMasPopular;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Carrera Más Participativa";
            worksheet.Cells[filaActual, 2].Value = estadisticas.CarreraMasParticipativa;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Semestre Más Participativo";
            worksheet.Cells[filaActual, 2].Value = estadisticas.SemestreMasParticipativo;
            filaActual += 2;

            // Autoajustar columnas
            worksheet.Cells.AutoFitColumns();

            return await package.GetAsByteArrayAsync();
        }

        public async Task<byte[]> ExportarAsistenciaAExcel(List<ReporteAsistenciaDTO> reportesAsistencia, FiltrosReporteDTO filtros)
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Participación");

            int filaActual = 1;

            // Título principal
            worksheet.Cells[filaActual, 1].Value = "REPORTE DE PARTICIPACIÓN - HORAS UNIVERSITARIAS";
            worksheet.Cells[filaActual, 1, filaActual, 11].Merge = true;
            worksheet.Cells[filaActual, 1].Style.Font.Size = 16;
            worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
            worksheet.Cells[filaActual, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells[filaActual, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[filaActual, 1].Style.Fill.BackgroundColor.SetColor(Color.Green);
            worksheet.Cells[filaActual, 1].Style.Font.Color.SetColor(Color.White);
            filaActual += 2;

            // Información del reporte
            worksheet.Cells[filaActual, 1].Value = "Fecha de generación:";
            worksheet.Cells[filaActual, 2].Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
            filaActual++;

            if (!string.IsNullOrEmpty(filtros.Periodo))
            {
                worksheet.Cells[filaActual, 1].Value = "Período:";
                worksheet.Cells[filaActual, 2].Value = filtros.Periodo;
                worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
                filaActual++;
            }

            filaActual++;

            // Resumen General
            worksheet.Cells[filaActual, 1].Value = "RESUMEN GENERAL";
            worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
            worksheet.Cells[filaActual, 1].Style.Font.Size = 14;
            worksheet.Cells[filaActual, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[filaActual, 1].Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
            filaActual++;

            var totalActividades = reportesAsistencia.Count;
            var totalInscritos = reportesAsistencia.Sum(r => r.TotalInscritos);
            var totalAsistentes = reportesAsistencia.Sum(r => r.TotalAsistentes);
            var carrerasDiversas = reportesAsistencia.Sum(r => r.CarrerasParticipantes);
            var promedioSemestre = reportesAsistencia.Any() ? reportesAsistencia.Average(r => r.PromedioSemestreParticipantes) : 0;

            worksheet.Cells[filaActual, 1].Value = "Actividades Totales";
            worksheet.Cells[filaActual, 2].Value = totalActividades;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Total Inscripciones";
            worksheet.Cells[filaActual, 2].Value = totalInscritos;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Total Asistencias";
            worksheet.Cells[filaActual, 2].Value = totalAsistentes;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Carreras Diversas";
            worksheet.Cells[filaActual, 2].Value = carrerasDiversas;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Promedio Semestre";
            worksheet.Cells[filaActual, 2].Value = $"{promedioSemestre:F1}";
            filaActual += 2;

            // Detalle de Participación por Actividad
            worksheet.Cells[filaActual, 1].Value = "DETALLE DE PARTICIPACIÓN POR ACTIVIDAD";
            worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
            worksheet.Cells[filaActual, 1].Style.Font.Size = 14;
            worksheet.Cells[filaActual, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[filaActual, 1].Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
            filaActual++;

            // Headers para la tabla de participación
            worksheet.Cells[filaActual, 1].Value = "Actividad";
            worksheet.Cells[filaActual, 2].Value = "Fecha";
            worksheet.Cells[filaActual, 3].Value = "Horario";
            worksheet.Cells[filaActual, 4].Value = "Modalidad";
            worksheet.Cells[filaActual, 5].Value = "Lugar";
            worksheet.Cells[filaActual, 6].Value = "Docente";
            worksheet.Cells[filaActual, 7].Value = "Inscritos";
            worksheet.Cells[filaActual, 8].Value = "Participantes";
            worksheet.Cells[filaActual, 9].Value = "Carreras Diversas";
            worksheet.Cells[filaActual, 10].Value = "Semestres Diversos";
            worksheet.Cells[filaActual, 11].Value = "Promedio Semestre";

            // Estilo para headers
            using (var range = worksheet.Cells[filaActual, 1, filaActual, 11])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.DarkGray);
                range.Style.Font.Color.SetColor(Color.White);
                range.Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }
            filaActual++;

            // Datos de actividades
            foreach (var reporte in reportesAsistencia)
            {
                worksheet.Cells[filaActual, 1].Value = reporte.NombreActividad;
                worksheet.Cells[filaActual, 2].Value = reporte.FechaActividad.ToString("dd/MM/yyyy");
                worksheet.Cells[filaActual, 3].Value = reporte.Horario;
                worksheet.Cells[filaActual, 4].Value = reporte.Modalidad;
                worksheet.Cells[filaActual, 5].Value = reporte.LugarAsignado;
                worksheet.Cells[filaActual, 6].Value = reporte.DocenteResponsable;
                worksheet.Cells[filaActual, 7].Value = reporte.TotalInscritos;
                worksheet.Cells[filaActual, 8].Value = reporte.TotalAsistentes;
                worksheet.Cells[filaActual, 9].Value = reporte.CarrerasParticipantes;
                worksheet.Cells[filaActual, 10].Value = reporte.SemestresParticipantes;
                worksheet.Cells[filaActual, 11].Value = $"{reporte.PromedioSemestreParticipantes:F1}";

                // Color según diversidad de carreras
                if (reporte.CarrerasParticipantes >= 5)
                {
                    using (var range = worksheet.Cells[filaActual, 1, filaActual, 11])
                    {
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.LightGreen);
                    }
                }
                else if (reporte.CarrerasParticipantes >= 3)
                {
                    using (var range = worksheet.Cells[filaActual, 1, filaActual, 11])
                    {
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    }
                }
                else
                {
                    using (var range = worksheet.Cells[filaActual, 1, filaActual, 11])
                    {
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.LightCoral);
                    }
                }

                // Bordes para cada fila
                using (var range = worksheet.Cells[filaActual, 1, filaActual, 11])
                {
                    range.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }

                filaActual++;
            }

            // Autoajustar columnas
            worksheet.Cells.AutoFitColumns();

            return await package.GetAsByteArrayAsync();
        }

        public async Task<byte[]> ExportarActividadesAExcel(List<ReporteActividadesDTO> reportesActividades, FiltrosReporteDTO filtros)
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Reporte de Actividades");

            int filaActual = 1;

            // Título principal
            worksheet.Cells[filaActual, 1].Value = "REPORTE DE ACTIVIDADES - HORAS UNIVERSITARIAS";
            worksheet.Cells[filaActual, 1, filaActual, 14].Merge = true;
            worksheet.Cells[filaActual, 1].Style.Font.Size = 16;
            worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
            worksheet.Cells[filaActual, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells[filaActual, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[filaActual, 1].Style.Fill.BackgroundColor.SetColor(Color.Blue);
            worksheet.Cells[filaActual, 1].Style.Font.Color.SetColor(Color.White);
            filaActual += 2;

            // Información del reporte
            worksheet.Cells[filaActual, 1].Value = "Fecha de generación:";
            worksheet.Cells[filaActual, 2].Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
            filaActual += 2;

            // Estadísticas Rápidas
            worksheet.Cells[filaActual, 1].Value = "ESTADÍSTICAS RÁPIDAS";
            worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
            worksheet.Cells[filaActual, 1].Style.Font.Size = 14;
            worksheet.Cells[filaActual, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[filaActual, 1].Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
            filaActual++;

            var totalActividades = reportesActividades.Count;
            var totalInscritos = reportesActividades.Sum(r => r.TotalInscritos);
            var totalAsistentes = reportesActividades.Sum(r => r.TotalAsistentes);
            var carrerasDiversas = reportesActividades.Sum(r => r.CarrerasParticipantes);
            var promedioSemestre = reportesActividades.Any() ? reportesActividades.Average(r => r.PromedioSemestreParticipantes) : 0;

            worksheet.Cells[filaActual, 1].Value = "Actividades";
            worksheet.Cells[filaActual, 2].Value = totalActividades;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Total Inscritos";
            worksheet.Cells[filaActual, 2].Value = totalInscritos;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Total Participantes";
            worksheet.Cells[filaActual, 2].Value = totalAsistentes;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Carreras Diversas";
            worksheet.Cells[filaActual, 2].Value = carrerasDiversas;
            filaActual++;

            worksheet.Cells[filaActual, 1].Value = "Promedio Semestre";
            worksheet.Cells[filaActual, 2].Value = $"{promedioSemestre:F1}";
            filaActual += 2;

            // Detalle de Actividades
            worksheet.Cells[filaActual, 1].Value = "DETALLE DE ACTIVIDADES";
            worksheet.Cells[filaActual, 1].Style.Font.Bold = true;
            worksheet.Cells[filaActual, 1].Style.Font.Size = 14;
            worksheet.Cells[filaActual, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[filaActual, 1].Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
            filaActual++;

            // Headers
            worksheet.Cells[filaActual, 1].Value = "Actividad";
            worksheet.Cells[filaActual, 2].Value = "Ponente";
            worksheet.Cells[filaActual, 3].Value = "Fecha";
            worksheet.Cells[filaActual, 4].Value = "Horario";
            worksheet.Cells[filaActual, 5].Value = "Modalidad";
            worksheet.Cells[filaActual, 6].Value = "Lugar";
            worksheet.Cells[filaActual, 7].Value = "Docente";
            worksheet.Cells[filaActual, 8].Value = "Período";
            worksheet.Cells[filaActual, 9].Value = "Inscritos";
            worksheet.Cells[filaActual, 10].Value = "Participantes";
            worksheet.Cells[filaActual, 11].Value = "Carreras Diversas";
            worksheet.Cells[filaActual, 12].Value = "Semestres Diversos";
            worksheet.Cells[filaActual, 13].Value = "Promedio Semestre";
            worksheet.Cells[filaActual, 14].Value = "Carrera Más Participativa";

            using (var range = worksheet.Cells[filaActual, 1, filaActual, 14])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.DarkGray);
                range.Style.Font.Color.SetColor(Color.White);
            }
            filaActual++;

            // Datos
            foreach (var actividad in reportesActividades)
            {
                worksheet.Cells[filaActual, 1].Value = actividad.NombreActividad;
                worksheet.Cells[filaActual, 2].Value = actividad.DatosPonente;
                worksheet.Cells[filaActual, 3].Value = actividad.FechaActividad.ToString("dd/MM/yyyy");
                worksheet.Cells[filaActual, 4].Value = actividad.Horario;
                worksheet.Cells[filaActual, 5].Value = actividad.Modalidad;
                worksheet.Cells[filaActual, 6].Value = actividad.LugarAsignado;
                worksheet.Cells[filaActual, 7].Value = actividad.DocenteResponsable;
                worksheet.Cells[filaActual, 8].Value = actividad.PeriodoHU;
                worksheet.Cells[filaActual, 9].Value = actividad.TotalInscritos;
                worksheet.Cells[filaActual, 10].Value = actividad.TotalAsistentes;
                worksheet.Cells[filaActual, 11].Value = actividad.CarrerasParticipantes;
                worksheet.Cells[filaActual, 12].Value = actividad.SemestresParticipantes;
                worksheet.Cells[filaActual, 13].Value = $"{actividad.PromedioSemestreParticipantes:F1}";
                worksheet.Cells[filaActual, 14].Value = actividad.CarreraMasParticipativa;

                // Color según diversidad de carreras
                if (actividad.CarrerasParticipantes >= 5)
                {
                    using (var range = worksheet.Cells[filaActual, 1, filaActual, 14])
                    {
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.LightGreen);
                    }
                }
                else if (actividad.CarrerasParticipantes >= 3)
                {
                    using (var range = worksheet.Cells[filaActual, 1, filaActual, 14])
                    {
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    }
                }

                filaActual++;
            }

            worksheet.Cells.AutoFitColumns();
            return await package.GetAsByteArrayAsync();
        }

        public string GenerarNombreArchivo(string tipoReporte, string formato, FiltrosReporteDTO filtros)
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var periodo = !string.IsNullOrEmpty(filtros.Periodo) ? $"_{filtros.Periodo}" : "";
            var carrera = !string.IsNullOrEmpty(filtros.Carrera) ? $"_{filtros.Carrera.Replace(" ", "")}" : "";

            return $"{tipoReporte}{periodo}{carrera}_{timestamp}.{formato.ToLower()}";
        }
    }
}