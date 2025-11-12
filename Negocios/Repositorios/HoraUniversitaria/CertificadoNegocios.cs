using System; 
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;

using iTextSharp.text;
using iTextSharp.text.pdf;

using Datos.IRepositorios.HoraUniversitaria;
using Entidades.Modelos.HoraUniversitaria;
using Microsoft.Extensions.Configuration;
using Org.BouncyCastle.Tls;

namespace Negocios.Repositorios.HoraUniversitaria
{
    public class CertificadoNegocios
    {
        private readonly IHoraUniversitariaRepositorio _horaUniversitariaRepositorio;
        private readonly IAsistenciaRepositorio _asistenciaRepositorio;
        private readonly IAlumnoRepositorio _alumnoRepositorio;
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public CertificadoNegocios(
            IHoraUniversitariaRepositorio horaUniversitariaRepositorio, 
            IAsistenciaRepositorio asistenciaRepositorio,
            IAlumnoRepositorio alumnoRepositorio,
            IUsuarioRepositorio usuarioRepositorio
            )
        {

            _horaUniversitariaRepositorio = horaUniversitariaRepositorio;
            _asistenciaRepositorio = asistenciaRepositorio;
            _alumnoRepositorio = alumnoRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
        }

        public async Task<List<E_CertificadoPDF>> ListarCertificadosPDF()
        {
            var certificados = await ListarCertificados();

            List<E_CertificadoPDF> certificadosPDF = new List<E_CertificadoPDF>();
            if (certificados.Count != 0)
            {
                foreach (var cert in certificados)
                {
                    var pdf = await GenerarCertificado(cert);
                    Console.WriteLine($"Por medio de la presente se hace constar que el/la alumno(a) " +
                    $"{cert.nombre}, con matrícula {cert.matricula}, " +
                    $"cursando el {cert.semestre}° semestre de la carrera de {cert.carrera}, " +
                    $"durante el periodo {cert.periodo}, ha cumplido con un mínimo de 8 asistencias " +
                                     $"a las actividades de créditos optativos programadas por esta institución.");
                    certificadosPDF.Add(new E_CertificadoPDF()
                    {
                        certificado = cert,
                        PDF = pdf
                    });

                    Console.WriteLine($"BYTES {pdf.Length}\n\n");
                }
            }

            return certificadosPDF;
        }
        private async Task<List<E_Certificado>> ListarCertificados()
        {
            var alumnos = await ListarAlumnosAcredoresCertificado();
            
            List<E_Certificado> certificados = new List<E_Certificado>();

            var periodoExist = await _horaUniversitariaRepositorio.ObtenerUltimoPeriodo();
            if(!periodoExist.Resultado || periodoExist.Entidad == null)
            {
                return certificados;
            }

            var periodo = periodoExist.Entidad;

            foreach (var alumno in alumnos)
            {
                var usuarioExist = await _usuarioRepositorio.ObtenerUsuarioPorId(alumno.IdUsuario);
                if(!usuarioExist.Resultado || usuarioExist.Entidad == null)
                {
                    continue;
                }
               
                var usuario = usuarioExist.Entidad;
                certificados.Add(new E_Certificado()
                {
                    nombre = usuario.Nombre,
                    semestre = alumno.Semestre,
                    matricula = alumno.Matricula,
                    correo = usuario.Correo,
                    carrera = alumno.Carrera,
                    periodo = periodo
                });
            }

            return certificados;
        }

        private async Task<IEnumerable<E_Alumno>> ListarAlumnosAcredoresCertificado()
        {
            var periodoExist = await _horaUniversitariaRepositorio.ObtenerUltimoPeriodo();
            if(!periodoExist.Resultado || periodoExist.Entidad == null)
            {
                return [];
            }

            var periodo = periodoExist.Entidad;

            var idsAlumnos = await _asistenciaRepositorio.ObtenerIdsAlumnoCertificados(periodo);

            if(!idsAlumnos.Any())
            {
                return [];
            }

            return await _alumnoRepositorio.ListarAlumnosPorIds(idsAlumnos.ToList());
        }

        public async Task<byte[]> GenerarCertificado(E_Certificado certificado)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                Document document = new Document(PageSize.LETTER, 50, 50, 50, 50); // Márgenes
                PdfWriter writer = PdfWriter.GetInstance(document, ms);

                document.Open();
                try
                {
                    string logoPath = "wwwroot/Imagenes/logo_fiad.png";

                    Image logo = Image.GetInstance(logoPath);
                    logo.ScaleToFit(70f, 70f);
                    logo.Alignment = Element.ALIGN_CENTER;

                    // Crear una tabla de una columna para centrar todo
                    PdfPTable headerTable = new PdfPTable(1);
                    headerTable.WidthPercentage = 100;

                    PdfPCell logoCell = new PdfPCell(logo);
                    logoCell.Border = Rectangle.NO_BORDER;
                    logoCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    logoCell.VerticalAlignment = Element.ALIGN_MIDDLE;

                    Phrase universityNamePhrase = new Phrase("Universidad Autónoma de Baja California",
                        FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16, BaseColor.BLACK));

                    PdfPCell textCell = new PdfPCell(universityNamePhrase);
                    textCell.Border = Rectangle.NO_BORDER;
                    textCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    textCell.VerticalAlignment = Element.ALIGN_MIDDLE;

                    headerTable.AddCell(logoCell);
                    headerTable.AddCell(textCell);

                    document.Add(headerTable);
                    document.Add(new Paragraph(" ")); // Espacio después del encabezado
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al cargar el logo: {ex.Message}");

                    // Texto centrado si falla el logo
                    Paragraph fallback = new Paragraph("Universidad Autónoma de Baja California",
                        FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 22, BaseColor.BLUE));
                    fallback.Alignment = Element.ALIGN_CENTER;
                    document.Add(fallback);
                }


                // 2. Fecha y lugar
                Paragraph dateLocation = new Paragraph($"Ensenada, Baja California a {DateTime.Now.ToString("dd")} de {DateTime.Now.ToString("MMMM", new System.Globalization.CultureInfo("es-ES"))} de {DateTime.Now.Year}",
                                                     FontFactory.GetFont(FontFactory.HELVETICA, 12));
                dateLocation.Alignment = Element.ALIGN_RIGHT;
                document.Add(dateLocation);
                document.Add(new Paragraph(" ")); // Espacio

                // 3. Saludo
                document.Add(new Paragraph("A quien corresponda:", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12)));
                document.Add(new Paragraph(" ")); // Espacio

                // 4. Cuerpo del Certificado - TEXTO NUEVO
                string cuerpoTexto = $"Por medio de la presente se hace constar que el/la alumno(a) " +
                                     $"{certificado.nombre}, con matrícula {certificado.matricula}, " +
                                     $"cursando el {certificado.semestre}° semestre de la carrera de {certificado.carrera}, " +
                                     $"durante el periodo {certificado.periodo}, ha cumplido con un mínimo de 8 asistencias " +
                                     $"a las actividades de créditos optativos programadas por esta institución.";
                Paragraph bodyParagraph1 = new Paragraph(cuerpoTexto, FontFactory.GetFont(FontFactory.HELVETICA, 12));
                bodyParagraph1.Alignment = Element.ALIGN_JUSTIFIED;
                document.Add(bodyParagraph1);
                document.Add(new Paragraph(" ")); // Espacio

                string cuerpoTexto2 = $"Por lo anterior, el/la alumno(a) es acreedor(a) de un (1) crédito optativo, " +
                                      $"para fines de su historial académico y cumplimiento de su plan de estudios.";
                Paragraph bodyParagraph2 = new Paragraph(cuerpoTexto2, FontFactory.GetFont(FontFactory.HELVETICA, 12));
                bodyParagraph2.Alignment = Element.ALIGN_JUSTIFIED;
                document.Add(bodyParagraph2);
                document.Add(new Paragraph(" ")); // Espacio

                string cuerpoTexto3 = "Se extiende el presente certificado para los fines que al interesado convengan.";
                Paragraph bodyParagraph3 = new Paragraph(cuerpoTexto3, FontFactory.GetFont(FontFactory.HELVETICA, 12));
                bodyParagraph3.Alignment = Element.ALIGN_JUSTIFIED;
                document.Add(bodyParagraph3);
                document.Add(new Paragraph(" ")); // Espacio

                // 5. Atentamente
                document.Add(new Paragraph("Atentamente,", FontFactory.GetFont(FontFactory.HELVETICA, 12)));
                document.Add(new Paragraph(" ")); // Espacio
                document.Add(new Paragraph(" ")); // Espacio
                document.Add(new Paragraph(" ")); // Espacio

                // 6. Firma y datos del Responsable de la Universidad (e.g., Dirección de Servicios Escolares)
                Paragraph signatureLine = new Paragraph("_________________________");
                signatureLine.Alignment = Element.ALIGN_CENTER;
                document.Add(signatureLine);

                Paragraph name = new Paragraph("Dr. [Nombre del Director]", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12)); // Cambia al nombre del director o responsable
                name.Alignment = Element.ALIGN_CENTER;
                document.Add(name);

                Paragraph position = new Paragraph("Director de Servicios Escolares", FontFactory.GetFont(FontFactory.HELVETICA, 12)); // Cambia el cargo
                position.Alignment = Element.ALIGN_CENTER;
                document.Add(position);

                document.Add(new Paragraph(" ")); // Espacio

                // 7. Dirección y Teléfono (Pie de página - de la Universidad)
                document.Add(new Paragraph(" ", FontFactory.GetFont(FontFactory.HELVETICA, 8)));

                Paragraph footer = new Paragraph("Universidad Autonoma de Baja California",
                                                 FontFactory.GetFont(FontFactory.HELVETICA, 9));
                footer.Alignment = Element.ALIGN_CENTER;
                document.Add(footer);

                footer = new Paragraph("Dirección: Carretera Transpeninsular Ensenada - Tijuana 3917, Zona Playitas, 22860 Ensenada, B.C.",
                                       FontFactory.GetFont(FontFactory.HELVETICA, 9));
                footer.Alignment = Element.ALIGN_CENTER;
                document.Add(footer);

                footer = new Paragraph("Teléfono: 646 175 0744",
                                       FontFactory.GetFont(FontFactory.HELVETICA, 9));
                footer.Alignment = Element.ALIGN_CENTER;
                document.Add(footer);

                document.Close();
                return ms.ToArray();
            }
        }
    }
}
