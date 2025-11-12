using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades.Modelos.HoraUniversitaria;
using Negocios.Repositorios.HoraUniversitaria;

namespace Servicios.Repositorios.HoraUniversitaria
{
    public class CertificadoServicios
    {
        readonly private CertificadoNegocios _certificadoNegocios;

        public CertificadoServicios(
            CertificadoNegocios certificadoNegocios)
        {
            _certificadoNegocios = certificadoNegocios;
        }

        public async Task<List<E_CertificadoPDF>> ListarCertificados()
        {
            return await _certificadoNegocios.ListarCertificadosPDF();
        }
    }
}
