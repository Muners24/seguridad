using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using Negocios.Repositorios.Actividad;
using Negocios.Repositorios.HoraUniversitaria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios.Repositorios.HoraUniversitaria
{
    public class ActividadServicios
    {
        private ActividadNegocios _actividadNegocios;
        public ActividadServicios(ActividadNegocios actividadNegocios)
        {
            _actividadNegocios = actividadNegocios;
        }

        public async Task<ResultadoAcciones> InsertarActividad(E_Actividad actividad)
        {
            return await _actividadNegocios.InsertarActividad(actividad);
        }

        public async Task<ResultadoAcciones> BorrarActividad(int idActividad)
        {
            return await _actividadNegocios.BorrarActividad(idActividad);
        }

        public async Task<ResultadoAcciones> ModificarActividad(E_Actividad actividad)
        {
            return await _actividadNegocios.ModificarActividad(actividad);
        }

        public async Task<ResultadoAcciones<E_Actividad>> ObtenerActividadPorId(int idActividad)
        {
            return await _actividadNegocios.ObtenerActividadPorId(idActividad);
        }

        public async Task<IEnumerable<E_Actividad>> ObtenerTodasLasActividadesHU(int idHoraUniversitaria)
        {
            return await _actividadNegocios.ObtenerTodasLasActividadesHU(idHoraUniversitaria);
        }

        public async Task<IEnumerable<E_Actividad>> ListarActividadesPorAlumno(int idUsuario)
        {
            return await _actividadNegocios.ListarActividadesAlumnoUltimoPeriodo(idUsuario);
        }
    }
}
