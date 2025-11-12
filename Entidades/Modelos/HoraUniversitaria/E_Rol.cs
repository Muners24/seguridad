using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Modelos.HoraUniversitaria
{
    public class E_Rol
    {
        public int IdRol { get; set; }
        public string Nombre { get; set; }
        public ICollection<E_Usuario> Usuarios { get; set; }
    }
}
