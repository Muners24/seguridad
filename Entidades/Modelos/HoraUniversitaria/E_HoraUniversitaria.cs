using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Modelos.HoraUniversitaria
{
    public class E_HoraUniversitaria
    {
        public int IdHoraUniversitaria { get; set; }
        public string Nombre { get; set; }
        public DateTime Fecha { get; set; }
        public string Periodo { get; set; }

        public ICollection<E_Actividad> Actividades { get; set; }
    }

}
