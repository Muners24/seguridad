using Entidades.Modelos.HoraUniversitaria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades.Generales;

namespace Datos.IRepositorios.HoraUniversitaria
{
    public interface IAlumnoRepositorio
    {
        public Task<ResultadoAcciones<E_Alumno>> ObtenerAlumnoPorMatricula(string matricula);
        public Task<ResultadoAcciones<E_Alumno>> ObtenerAlumnoPorIdUsuario(int idUsuario);
        public Task<IEnumerable<E_Alumno>> ListarAlumnosPorIds(List<int> idAlumnos);
    }
}
