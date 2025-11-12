using Datos.IRepositorios.HoraUniversitaria;
using Datos.Repositorios.HoraUniversitaria;
using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using System.Text.RegularExpressions;

namespace Negocios.Repositorios.HoraUniversitaria
{
    public class HoraUniversitariaNegocios
    {
        private readonly IHoraUniversitariaRepositorio _HURepositorio;

        public HoraUniversitariaNegocios(IHoraUniversitariaRepositorio horaRepositorio)
        {
            _HURepositorio = horaRepositorio;
        }

        public async Task<ResultadoAcciones> InsertarHoraUniversitaria(E_HoraUniversitaria horaUniversitaria)
        {
            

            var resultadoValidacion = ValidarHoraUniversitaria(horaUniversitaria);
            if (!resultadoValidacion.Resultado)
                return resultadoValidacion;

            try
            {
                return await _HURepositorio.InsertarHoraUniversitaria(horaUniversitaria);
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones
                {
                    Mensajes = { "Error al insertar la hora universitaria.", ex.Message },
                    Resultado = false
                };
            }
        }

        public async Task<ResultadoAcciones> BorrarHoraUniversitaria(int idHoraUniversitaria)
        {
            if (idHoraUniversitaria <= 0)
            {
                return new ResultadoAcciones
                {
                    Mensajes = { "El ID de la hora universitaria no es válido." },
                    Resultado = false
                };
            }
            var exist = await _HURepositorio.ObtenerHoraUniversitariaPorId(idHoraUniversitaria);

            if (!exist.Resultado)
            {
                return exist; 
            }

            try
            {
                return await _HURepositorio.BorrarHoraUniversitaria(idHoraUniversitaria);
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones
                {
                    Mensajes = { "Error inesperado al eliminar la hora universitaria.", ex.Message },
                    Resultado = false
                };
            }
        }

        public async Task<ResultadoAcciones> ModificarHoraUniversitaria(E_HoraUniversitaria horaUniversitaria)
        {
            if (horaUniversitaria == null || horaUniversitaria.IdHoraUniversitaria <= 0)
            {
                return new ResultadoAcciones
                {
                    Mensajes = { "Datos inválidos para la hora universitaria." },
                    Resultado = false
                };
            }

            var resultadoValidacion = ValidarHoraUniversitaria(horaUniversitaria);
            if (!resultadoValidacion.Resultado)
                return resultadoValidacion;

            var exist = await _HURepositorio.ObtenerHoraUniversitariaPorId(horaUniversitaria.IdHoraUniversitaria);
            if (!exist.Resultado)
            {
                return exist;
            }

            try
            {
                return await _HURepositorio.ModificarHoraUniversitaria(horaUniversitaria);
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones
                {
                    Mensajes = { "Error al modificar la hora universitaria.", ex.Message },
                    Resultado = false
                };
            }
        }

        public async Task<ResultadoAcciones<E_HoraUniversitaria>> ObtenerHoraUniversitariaPorId(int idHoraUniversitaria)
        {
            if (idHoraUniversitaria <= 0)
            {
                return new ResultadoAcciones<E_HoraUniversitaria>
                {
                    Mensajes = { "El ID no es válido." },
                    Resultado = false
                };
            }

            try
            {
                return await _HURepositorio.ObtenerHoraUniversitariaPorId(idHoraUniversitaria);
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<E_HoraUniversitaria>
                {
                    Mensajes = { "Error al obtener la hora universitaria.", ex.Message },
                    Resultado = false
                };
            }
        }

        public async Task<IEnumerable<E_HoraUniversitaria>> ListarHorasUniversitarias()
        {
            return await _HURepositorio.ObtenerTodasLasHoraUniversitarias();
            // try
            // {
            //     return await _HURepositorio.ObtenerTodasLasHoraUniversitarias();
            // }
            // catch
            // {
            //     return [];
            // }
        }

        private ResultadoAcciones ValidarHoraUniversitaria(E_HoraUniversitaria hora)
        {
            ResultadoAcciones resultado = new() { Resultado = true };

            if (hora == null)
            {
                resultado.Mensajes.Add("La hora universitaria no contiene datos válidos.");
                resultado.Resultado = false;
                return resultado;
            }

            if (string.IsNullOrWhiteSpace(hora.Nombre))
            {
                resultado.Mensajes.Add("El título de la hora universitaria es obligatorio.");
                resultado.Resultado = false;
            }

            if (string.IsNullOrEmpty(hora.Periodo))
            {
                resultado.Mensajes.Add("El periodo de la hora universitaria es obligatorio.");
                resultado.Resultado = false;
            }            if (hora.Fecha == default)
            {
                resultado.Mensajes.Add("La fecha de la hora universitaria es obligatoria.");
                resultado.Resultado = false;
            }

            // Se eliminó la validación de fecha futura aquí

            return resultado;
        }
    }
}
