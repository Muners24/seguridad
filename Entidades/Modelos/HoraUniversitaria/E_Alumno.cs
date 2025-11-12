using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Modelos.HoraUniversitaria
{
    public class E_Alumno
    {
        public int IdAlumno { get; set; }
        public int IdUsuario { get; set; } // Clave foránea hacia Usuario
        public string Matricula { get; set; }
        public string Facultad { get; set; }
        public string Carrera { get; set; }
        public int Semestre { get; set; }

        // Propiedad de navegación hacia Usuario
        public E_Usuario Usuario { get; set; }

        // Colecciones de navegación
        public ICollection<E_Asistencia> Asistencias { get; set; }
        public ICollection<E_ConstanciaCreditoOptativo> Constancias { get; set; }
    }
}
