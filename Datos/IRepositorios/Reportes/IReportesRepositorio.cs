using Entidades.DTO.Reportes;
using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;

namespace Datos.IRepositorios.Reportes
{
    public interface IReportesRepositorio
    {
        Task<ResultadoAcciones<ReporteEstadisticasDTO>> GenerarReporteEstadisticas(FiltrosReporteDTO filtros);
        Task<ResultadoAcciones<List<ReporteAsistenciaDTO>>> GenerarReporteAsistencia(FiltrosReporteDTO filtros);
        Task<ResultadoAcciones<List<ReporteActividadesDTO>>> GenerarReporteActividades(FiltrosReporteDTO filtros);
        Task<ResultadoAcciones<ReporteCompletoDTO>> GenerarReporteCompleto(FiltrosReporteDTO filtros);
        // Métodos auxiliares para obtener datos para filtros
        Task<List<string>> ObtenerCarrerasDisponibles();
        Task<List<string>> ObtenerModalidadesDisponibles();
        Task<List<string>> ObtenerPeriodosDisponibles();
        Task<List<string>> ObtenerFacultadesDisponibles();
        Task<List<int>> ObtenerSemestresDisponibles();
        
        // Método para validar disponibilidad de datos
        Task<bool> ValidarDisponibilidadDatos(FiltrosReporteDTO filtros);
    }
}