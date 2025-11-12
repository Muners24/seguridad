using Datos.IRepositorios.HoraUniversitaria;
using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using Negocios.Repositorios.HoraUniversitaria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios.Repositorios.HoraUniversitaria
{
    public class HoraUniversitariaServicios
    {
        private HoraUniversitariaNegocios _HUNegocios;
        public HoraUniversitariaServicios(HoraUniversitariaNegocios horaUniversitariaNegocios)
        {
            _HUNegocios = horaUniversitariaNegocios;
        }

        public async Task<ResultadoAcciones> InsertarHoraUniversitaria(E_HoraUniversitaria horaUniversitaria)
        {
            return await _HUNegocios.InsertarHoraUniversitaria(horaUniversitaria);
        }

        public async Task<ResultadoAcciones> BorrarHoraUniversitaria(int idHoraUniversitaria)
        {
            return await _HUNegocios.BorrarHoraUniversitaria(idHoraUniversitaria);
        }

        public async Task<ResultadoAcciones> ModificarHoraUniversitaria(E_HoraUniversitaria horaUniversitaria)
        {
            return await _HUNegocios.ModificarHoraUniversitaria(horaUniversitaria);
        }

        public async Task<ResultadoAcciones<E_HoraUniversitaria>> ObtenerHoraUniversitariaPorId(int idHoraUniversitaria)
        {
            return await _HUNegocios.ObtenerHoraUniversitariaPorId(idHoraUniversitaria);
        }

        public async Task<IEnumerable<E_HoraUniversitaria>> ListarHorasUniversitarias()
        {
            return await _HUNegocios.ListarHorasUniversitarias();
        }

        public async Task<ResultadoAcciones<E_HoraUniversitaria>> ObtenerUltimaHoraUniversitaria()
        {
            var horas = await _HUNegocios.ListarHorasUniversitarias();
            if (horas == null || !horas.Any())
            {
                return new ResultadoAcciones<E_HoraUniversitaria>
                {
                    Mensajes = { "No se encontraron horas universitarias." },
                    Resultado = false
                };
            }

            var ultimaHora = horas.OrderByDescending(h => h.Fecha).FirstOrDefault();
            return new ResultadoAcciones<E_HoraUniversitaria>
            {
                Entidad = ultimaHora,
                Resultado = true,
                Mensajes = { "Última hora universitaria obtenida correctamente." }
            };
        }

    }
}
