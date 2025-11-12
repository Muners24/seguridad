using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.IRepositorios.HoraUniversitaria
{
    public interface IActividadRepositorio
    {
        public Task<ResultadoAcciones<E_Actividad>> InsertarActividad(E_Actividad Actividad);
        public Task<ResultadoAcciones> BorrarActividad(int idActividad);
        public Task<ResultadoAcciones<E_Actividad>> ModificarActividad(E_Actividad Actividad);
        public Task<ResultadoAcciones<E_Actividad>> ObtenerActividadPorId(int idActividad);
        public Task<IEnumerable<E_Actividad>> ObtenerTodasLasActividadesHU(int idHoraUniversitaria);
        public Task<IEnumerable<E_Actividad>> ObtenerActividadesPorIds(List<int> idActividades);
    }
}
