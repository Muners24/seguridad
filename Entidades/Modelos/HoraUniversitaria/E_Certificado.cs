using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Modelos.HoraUniversitaria
{
    public class E_Certificado
    {
        public string nombre;
        public string carrera;
        public int semestre;
        public string matricula;
        public string correo;
        public string periodo;
    }
    public class E_CertificadoPDF
    {
        public E_Certificado certificado;
        public byte[] PDF;
    }
}
