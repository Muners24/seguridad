using Datos.Repositorios.HoraUniversitaria;


namespace Servicios.Repositorios.HoraUniversitaria
{
    public class PosterServicios
    {
        private PosterNegocios _posterNegocios;

        public PosterServicios(PosterNegocios posterNegocios)
        {
            _posterNegocios = posterNegocios;
        }

        public async Task<byte[]> GenerarPoster(int idHoraUniversitaria)
        {
            return await _posterNegocios.GenerarPoster(idHoraUniversitaria);
        }
    }
}
