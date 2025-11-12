using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Entidades.Modelos.HoraUniversitaria
{
    public class E_Usuario
    {
        public int IdUsuario { get; set; }
        public int IdRol {  get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Contraseña { get; set; }
        public E_Alumno Alumno { get; set; }
        public E_Rol Rol { get; set; }
        public ICollection<E_Actividad> Actividades { get; set; }
    }
}
