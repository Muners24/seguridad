using Entidades.DTO.Reportes;

namespace Servicios.Repositorios.Reportes
{
    public class EstadoReportesServicio
    {
        private ReporteCompletoDTO _ultimoReporteCompleto;
        private FiltrosReporteDTO _ultimosFiltros;

        public ReporteCompletoDTO UltimoReporteCompleto
        {
            get => _ultimoReporteCompleto;
            set => _ultimoReporteCompleto = value;
        }

        public FiltrosReporteDTO UltimosFiltros
        {
            get => _ultimosFiltros;
            set => _ultimosFiltros = value;
        }

        public void GuardarReporteCompleto(ReporteCompletoDTO reporte, FiltrosReporteDTO filtros)
        {
            _ultimoReporteCompleto = reporte;
            _ultimosFiltros = filtros;
        }

        public void LimpiarDatos()
        {
            _ultimoReporteCompleto = null;
            _ultimosFiltros = null;
        }

        public bool TieneReporteCompleto()
        {
            return _ultimoReporteCompleto != null;
        }
    }
}