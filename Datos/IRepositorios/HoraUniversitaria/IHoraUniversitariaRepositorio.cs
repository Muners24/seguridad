using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.IRepositorios.HoraUniversitaria
{
    public interface IHoraUniversitariaRepositorio
    {
        public Task<ResultadoAcciones<E_HoraUniversitaria>> InsertarHoraUniversitaria(E_HoraUniversitaria HoraUniversitaria);
        public Task<ResultadoAcciones> BorrarHoraUniversitaria(int idHoraUniversitaria);
        public Task<ResultadoAcciones<E_HoraUniversitaria>> ModificarHoraUniversitaria(E_HoraUniversitaria HoraUniversitaria);
        public Task<ResultadoAcciones<E_HoraUniversitaria>> ObtenerHoraUniversitariaPorId(int idHoraUniversitaria);
        public Task<IEnumerable<E_HoraUniversitaria>> ObtenerTodasLasHoraUniversitarias();
        public Task<ResultadoAcciones<string>> ObtenerUltimoPeriodo();
        //public Task<IEnumerable<E_HoraUniversitaria?>> ObtenerHoraUniversitariaPorCriterio(string criterioBusqueda);
    }
}
