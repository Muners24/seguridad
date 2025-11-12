using Entidades.DTO.Reportes;
using Entidades.Generales;
using Negocios.Repositorios.Reportes;

namespace Servicios.Repositorios.Reportes
{
    public class ReportesServicios
    {
        private readonly ReportesNegocios _reportesNegocios;
        private readonly ExportacionServicios _exportacionServicios;

        public ReportesServicios(ReportesNegocios reportesNegocios, ExportacionServicios exportacionServicios)
        {
            _reportesNegocios = reportesNegocios;
            _exportacionServicios = exportacionServicios;
        }

        public async Task<ResultadoAcciones<ReporteEstadisticasDTO>> GenerarReporteEstadisticas(FiltrosReporteDTO filtros)
        {
            return await _reportesNegocios.GenerarReporteEstadisticas(filtros);
        }

        public async Task<ResultadoAcciones<List<ReporteAsistenciaDTO>>> GenerarReporteAsistencia(FiltrosReporteDTO filtros)
        {
            return await _reportesNegocios.GenerarReporteAsistencia(filtros);
        }

        public async Task<ResultadoAcciones<List<ReporteActividadesDTO>>> GenerarReporteActividades(FiltrosReporteDTO filtros)
        {
            return await _reportesNegocios.GenerarReporteActividades(filtros);
        }

        public async Task<ResultadoAcciones<ReporteCompletoDTO>> GenerarReporteCompleto(FiltrosReporteDTO filtros)
        {
            return await _reportesNegocios.GenerarReporteCompleto(filtros);
        }

        public async Task<List<string>> ObtenerCarrerasDisponibles()
        {
            return await _reportesNegocios.ObtenerCarrerasDisponibles();
        }

        public async Task<List<string>> ObtenerModalidadesDisponibles()
        {
            return await _reportesNegocios.ObtenerModalidadesDisponibles();
        }

        public async Task<List<string>> ObtenerPeriodosDisponibles()
        {
            return await _reportesNegocios.ObtenerPeriodosDisponibles();
        }
        public async Task<List<string>> ObtenerFacultadesDisponibles()
        {
            return await _reportesNegocios.ObtenerFacultadesDisponibles();
        }

        public async Task<List<int>> ObtenerSemestresDisponibles()
        {
            return await _reportesNegocios.ObtenerSemestresDisponibles();
        }

        #region Métodos de Exportación

        // Exportación de Estadísticas
        public async Task<byte[]> ExportarEstadisticasAExcel(FiltrosReporteDTO filtros)
        {
            var resultado = await GenerarReporteEstadisticas(filtros);
            if (!resultado.Resultado || resultado.Entidad == null)
                throw new Exception($"Error al generar reporte: {string.Join(", ", resultado.Mensajes)}");

            return await _exportacionServicios.ExportarEstadisticasAExcel(resultado.Entidad, filtros);
        }

        // Exportación de Asistencia
        public async Task<byte[]> ExportarAsistenciaAExcel(FiltrosReporteDTO filtros)
        {
            var resultado = await GenerarReporteAsistencia(filtros);
            if (!resultado.Resultado || resultado.Entidad == null)
                throw new Exception($"Error al generar reporte: {string.Join(", ", resultado.Mensajes)}");

            return await _exportacionServicios.ExportarAsistenciaAExcel(resultado.Entidad, filtros);
        }

        // Exportación de Actividades
        public async Task<byte[]> ExportarActividadesAExcel(FiltrosReporteDTO filtros)
        {
            var resultado = await GenerarReporteActividades(filtros);
            if (!resultado.Resultado || resultado.Entidad == null)
                throw new Exception($"Error al generar reporte: {string.Join(", ", resultado.Mensajes)}");

            return await _exportacionServicios.ExportarActividadesAExcel(resultado.Entidad, filtros);
        }

        #endregion

        #region Métodos de Descarga Excel con Base64
        
        public async Task<(string NombreArchivo, string Base64)> DescargarReporteEstadisticasExcel(FiltrosReporteDTO filtros)
        {
            var bytesExcel = await ExportarEstadisticasAExcel(filtros);
            var nombreArchivo = GenerarNombreArchivo("Estadisticas", "xlsx", filtros);
            var base64 = Convert.ToBase64String(bytesExcel);
            
            return (nombreArchivo, base64);
        }

        public async Task<(string NombreArchivo, string Base64)> DescargarReporteAsistenciaExcel(FiltrosReporteDTO filtros)
        {
            var bytesExcel = await ExportarAsistenciaAExcel(filtros);
            var nombreArchivo = GenerarNombreArchivo("Asistencia", "xlsx", filtros);
            var base64 = Convert.ToBase64String(bytesExcel);
            
            return (nombreArchivo, base64);
        }

        public async Task<(string NombreArchivo, string Base64)> DescargarReporteActividadesExcel(FiltrosReporteDTO filtros)
        {
            var bytesExcel = await ExportarActividadesAExcel(filtros);
            var nombreArchivo = GenerarNombreArchivo("Actividades", "xlsx", filtros);
            var base64 = Convert.ToBase64String(bytesExcel);
            
            return (nombreArchivo, base64);
        }        public async Task<(string NombreArchivo, string Base64)> DescargarReporteCompletoExcel(FiltrosReporteDTO filtros)
        {
            // Generar el reporte completo y luego exportarlo usando ExportacionReportesNegocios
            var resultado = await GenerarReporteCompleto(filtros);
            if (!resultado.Resultado || resultado.Entidad == null)
                throw new Exception($"Error al generar reporte completo: {string.Join(", ", resultado.Mensajes)}");

            // Usar ExportacionReportesNegocios para el reporte completo
            var exportacionNegocios = new Negocios.Repositorios.Reportes.ExportacionReportesNegocios();
            var bytesExcel = exportacionNegocios.ExportarReporteAExcel(resultado.Entidad, "Reporte Completo");
            var nombreArchivo = GenerarNombreArchivo("Completo", "xlsx", filtros);
            var base64 = Convert.ToBase64String(bytesExcel);
            
            return (nombreArchivo, base64);
        }

        // Método de exportación directo para el reporte completo
        public async Task<byte[]> ExportarReporteCompletoAExcel(FiltrosReporteDTO filtros)
        {
            var resultado = await GenerarReporteCompleto(filtros);
            if (!resultado.Resultado || resultado.Entidad == null)
                throw new Exception($"Error al generar reporte completo: {string.Join(", ", resultado.Mensajes)}");

            var exportacionNegocios = new Negocios.Repositorios.Reportes.ExportacionReportesNegocios();
            return exportacionNegocios.ExportarReporteAExcel(resultado.Entidad, "Reporte Completo");
        }

        #endregion

        #region Métodos de utilidad para la exportación

        public string GenerarNombreArchivo(string tipoReporte, string formato, FiltrosReporteDTO filtros)
        {
            return _exportacionServicios.GenerarNombreArchivo(tipoReporte, formato, filtros);
        }

        public string GenerarNombreArchivo(string tipoReporte, FiltrosReporteDTO filtros)
        {
            var fecha = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var nombre = $"Reporte_{tipoReporte}_{fecha}";

            if (!string.IsNullOrEmpty(filtros.Periodo))
                nombre += $"_Periodo_{filtros.Periodo}";

            if (!string.IsNullOrEmpty(filtros.Carrera))
                nombre += $"_Carrera_{filtros.Carrera.Replace(" ", "_")}";

            return nombre;
        }
        public Dictionary<string, object> ObtenerMetadatosReporte(FiltrosReporteDTO filtros)
        {
            return new Dictionary<string, object>
            {
                { "FechaGeneracion", DateTime.Now },
                { "Filtros", filtros },
                { "Sistema", "SGHU - Sistema de Gestión de Horas Universitarias" },
                { "Universidad", "Universidad Autónoma de Baja California" },
                { "Facultad", "Facultad de Ingeniería, Arquitectura y Diseño" }
            };
        }

        #endregion
    }
}