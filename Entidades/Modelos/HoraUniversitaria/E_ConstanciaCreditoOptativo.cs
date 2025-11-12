using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Modelos.HoraUniversitaria
{
    public class E_ConstanciaCreditoOptativo
    {
        public int IdCreditoOptativo { get; set; }

        public int IdAlumno { get; set; }
        public E_Alumno Alumno { get; set; }

        public int Semestre { get; set; }
        public DateTime FechaEmision { get; set; }
    }
}
