using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;

namespace Datos.IRepositorios.HoraUniversitaria
{
    public interface IAsistenciaRepositorio
    {
        public Task<ResultadoAcciones<E_Asistencia>> TomarAsistencia(string matricula,int idActividad);
        public Task<ResultadoAcciones<E_Asistencia>> ObtenerAsistencia(int idAlumno,int idActividad);
        public Task<IEnumerable<E_Asistencia>> ObtenerAsistenciasPorActividad(int idActividad);
        public Task<IEnumerable<E_Asistencia>> ObtenerAsistenciasPorAlumnoPeriodo(int idAlumno, string periodo);
        public Task<IEnumerable<int>> ObtenerIdsAlumnoCertificados(string periodo);
    }
}
