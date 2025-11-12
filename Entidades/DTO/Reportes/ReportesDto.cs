using System.ComponentModel.DataAnnotations;

namespace Entidades.DTO.Reportes
{
    public class FiltrosReporteDTO
    {
        public string Carrera { get; set; }
        public int? Semestre { get; set; }
        public string Modalidad { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string TipoActividad { get; set; }
        public string EstadoAsistencia { get; set; }
        public string Periodo { get; set; }
        public string Facultad { get; set; }

        // Nuevos filtros avanzados
        public int? MinimoParticipantes { get; set; }
        public string OrdenarPor { get; set; }
        public string DocenteResponsable { get; set; }
        public string Lugar { get; set; }
        public int? MinimoInscritos { get; set; }
        public string Estado { get; set; }
        public int? MinimoDiversidad { get; set; }
    }

    public class ReporteAsistenciaDTO
    {
        public int IdActividad { get; set; }
        public string NombreActividad { get; set; }
        public DateTime FechaActividad { get; set; }
        public string Horario { get; set; }
        public string Modalidad { get; set; }
        public string LugarAsignado { get; set; }
        public string DocenteResponsable { get; set; }
        public string PeriodoHU { get; set; }
        public string NombreHoraUniversitaria { get; set; }
        public int TotalInscritos { get; set; }
        public int TotalAsistentes { get; set; }
        public int CarrerasParticipantes { get; set; } // Cantidad de carreras diferentes
        public int SemestresParticipantes { get; set; } // Cantidad de semestres diferentes
        public decimal PromedioSemestreParticipantes { get; set; } // Semestre promedio de participantes
        public List<AsistenciaAlumnoDTO> DetalleAsistencia { get; set; } = new();
    }

    public class AsistenciaAlumnoDTO
    {
        public string Matricula { get; set; }
        public string NombreCompleto { get; set; }
        public string Carrera { get; set; }
        public int Semestre { get; set; }
        public string Facultad { get; set; }
        public bool Asistio { get; set; }
    }

    public class ReporteEstadisticasDTO
    {
        public int TotalHorasUniversitarias { get; set; }
        public int TotalActividades { get; set; }
        public int TotalAlumnosParticipantes { get; set; }
        public int TotalCarrerasParticipantes { get; set; } // Diversidad de carreras
        public decimal PromedioActividadesPorHU { get; set; }
        public decimal PromedioParticipantesPorActividad { get; set; }
        public decimal PromedioSemestreParticipantes { get; set; } // Semestre promedio general
        public string ModalidadMasPopular { get; set; }
        public string CarreraMasParticipativa { get; set; }
        public string PeriodoMasActivo { get; set; }
        public int SemestreMasParticipativo { get; set; }
        public List<EstadisticasPorCarreraDTO> EstadisticasPorCarrera { get; set; } = new();
        public List<EstadisticasPorModalidadDTO> EstadisticasPorModalidad { get; set; } = new();
        public List<EstadisticasPorPeriodoDTO> EstadisticasPorPeriodo { get; set; } = new();
        public List<EstadisticasPorHoraUniversitariaDTO> EstadisticasPorHoraUniversitaria { get; set; } = new();
        public List<TendenciaParticipacionDTO> TendenciaParticipacion { get; set; } = new();
    }

    public class EstadisticasPorCarreraDTO
    {
        public string NombreCarrera { get; set; }
        public string AliasCarrera { get; set; }
        public int TotalEstudiantes { get; set; }
        public int EstudiantesParticipantes { get; set; }
        public decimal PorcentajeParticipacion { get; set; }
        public int TotalInscripciones { get; set; }
        public decimal PromedioInscripcionesPorEstudiante { get; set; }
        public decimal PromedioSemestreParticipantes { get; set; } // Semestre promedio de participantes
        public string ActividadMasPopular { get; set; }
        public string ModalidadPreferida { get; set; }
    }

    public class EstadisticasPorModalidadDTO
    {
        public string Modalidad { get; set; }
        public int TotalActividades { get; set; }
        public int TotalParticipantes { get; set; }
        public int CarrerasDiversas { get; set; } // Cantidad de carreras diferentes que usan esta modalidad
        public decimal PromedioParticipantesPorActividad { get; set; }
        public decimal PorcentajeDelTotal { get; set; }
        public decimal PromedioSemestreParticipantes { get; set; }
        public List<string> CarrerasMasParticipativas { get; set; } = new();
    }

    public class EstadisticasPorPeriodoDTO
    {
        public string Periodo { get; set; }
        public int TotalHorasUniversitarias { get; set; }
        public int TotalActividades { get; set; }
        public int TotalParticipantes { get; set; }
        public int CarrerasDiversas { get; set; } // Diversidad de carreras en el periodo
        public decimal PromedioActividadesPorHU { get; set; }
        public decimal PromedioSemestreParticipantes { get; set; }
        public string ModalidadMasUsada { get; set; }
        public DateTime? FechaPrimeraActividad { get; set; }
        public DateTime? FechaUltimaActividad { get; set; }
    }

    public class EstadisticasPorHoraUniversitariaDTO
    {
        public int IdHoraUniversitaria { get; set; }
        public string NombreHoraUniversitaria { get; set; }
        public string Periodo { get; set; }
        public DateTime FechaHU { get; set; }
        public int TotalActividades { get; set; }
        public int TotalParticipantes { get; set; }
        public int CarrerasDiversas { get; set; } // Diversidad de carreras
        public int SemestresParticipantes { get; set; } // Diversidad de semestres
        public decimal PromedioParticipantesPorActividad { get; set; }
        public decimal PromedioSemestreParticipantes { get; set; }
        public List<string> ModalidadesUtilizadas { get; set; } = new();
        public List<string> CarrerasParticipantes { get; set; } = new();
        public string ActividadMasPopular { get; set; }
    }

    public class TendenciaParticipacionDTO
    {
        public string Periodo { get; set; }
        public DateTime Fecha { get; set; }
        public int TotalParticipantes { get; set; }
        public int TotalActividades { get; set; }
        public int CarrerasDiversas { get; set; }
        public decimal PromedioParticipacionPorActividad { get; set; }
        public decimal PromedioSemestreParticipantes { get; set; }
    }

    public class ReporteActividadesDTO
    {
        public int IdActividad { get; set; }
        public string NombreActividad { get; set; }
        public string DatosPonente { get; set; }
        public DateTime FechaActividad { get; set; }
        public string Horario { get; set; }
        public string Modalidad { get; set; }
        public string LugarAsignado { get; set; }
        public string DocenteResponsable { get; set; }
        public string PeriodoHU { get; set; }
        public string NombreHoraUniversitaria { get; set; }
        public int TotalInscritos { get; set; }
        public int TotalAsistentes { get; set; }
        public int CarrerasParticipantes { get; set; } // Cantidad de carreras diferentes
        public int SemestresParticipantes { get; set; } // Cantidad de semestres diferentes
        public decimal PromedioSemestreParticipantes { get; set; }
        public List<string> NombresCarrerasParticipantes { get; set; } = new();
        public List<int> ListaSemestresParticipantes { get; set; } = new();
        public string CarreraMasParticipativa { get; set; }
        public int SemestreMasParticipativo { get; set; }
    }

    public class ResumenGeneralDTO
    {
        public DateTime FechaGeneracion { get; set; }
        public FiltrosReporteDTO FiltrosAplicados { get; set; } = new();
        public int TotalRegistros { get; set; }
        public string TipoReporte { get; set; }
        public string GeneradoPor { get; set; }
    }

    public class ReporteCompletoDTO
    {
        public ResumenGeneralDTO ResumenGeneral { get; set; } = new();
        public ReporteEstadisticasDTO Estadisticas { get; set; }
        public List<ReporteAsistenciaDTO> ReportesAsistencia { get; set; } = new();
        public List<ReporteActividadesDTO> ReportesActividades { get; set; } = new();
    }
}