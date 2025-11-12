using System.ComponentModel.DataAnnotations.Schema;

namespace Entidades.Modelos.HoraUniversitaria
{
    public class E_Actividad
    {
        public int IdActividad { get; set; }
        public int IdHoraUniversitaria { get; set; }
        // Propiedades de navegación
        [ForeignKey("IdHoraUniversitaria")]
        public E_HoraUniversitaria HoraUniversitaria { get; set; }
        public int IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public E_Usuario Usuario { get; set; }
        public string NombreActividad { get; set; }
        public string LugarAsignado { get; set; }
        public string Horario { get; set; }
        public string Modalidad { get; set; }
        public string DatosPonente { get; set; }
        public string Link { get; set; }
        public ICollection<E_Asistencia> Asistencias { get; set; }
    }
}