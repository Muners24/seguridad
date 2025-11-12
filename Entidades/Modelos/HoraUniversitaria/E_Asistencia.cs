using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Modelos.HoraUniversitaria
{
    public class E_Asistencia
    {
        public int IdAsistencia { get; set; }

        public int IdActividad { get; set; }
        public E_Actividad Actividad { get; set; }
        public int IdAlumno { get; set; }
        public E_Alumno Alumno { get; set; }

    }

}
