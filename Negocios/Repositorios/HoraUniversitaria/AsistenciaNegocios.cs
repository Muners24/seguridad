using Datos.IRepositorios.HoraUniversitaria;
using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using System.Net;

using MailKit.Security;
using MimeKit.Text;
using MailKit.Net.Smtp;
using MimeKit;

using Microsoft.Extensions.Configuration;

namespace Negocios.Repositorios.HoraUniversitaria
{
    public class AsistenciaNegocios
    {
        private readonly IAsistenciaRepositorio _asistenciaRepositorio;
        private readonly IAlumnoRepositorio _alumnoRepositorio;
        private readonly IActividadRepositorio _actividadRepositorio;
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IConfiguration _config;

        public AsistenciaNegocios(
            IAsistenciaRepositorio asistenciaRepositorio,
            IAlumnoRepositorio alumnoRepositorio,
            IActividadRepositorio actividadRepositorio,
            IUsuarioRepositorio usuarioRepositorio,
            IConfiguration config
            )
        {
            _asistenciaRepositorio = asistenciaRepositorio;
            _alumnoRepositorio = alumnoRepositorio;
            _actividadRepositorio = actividadRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
            _config = config;
        }

        public async Task<ResultadoAcciones<E_Asistencia>> TomarAsistencia(string matricula,int idActividad)
        {
            var alumnoExist = await _alumnoRepositorio.ObtenerAlumnoPorMatricula(matricula);
            if (!alumnoExist.Resultado || alumnoExist.Entidad == null)
            {
                return new ResultadoAcciones<E_Asistencia>
                {
                    Resultado = false,
                    Mensajes = { $"No existe un alumno con matricula {matricula}" }
                };
            }

            var actividadExist = await _actividadRepositorio.ObtenerActividadPorId(idActividad);
            
            if(!actividadExist.Resultado || actividadExist.Entidad == null)
            {
                return new ResultadoAcciones<E_Asistencia>
                {
                    Resultado = false,
                    Mensajes = { $"No existe una actividad con la ID {idActividad}" }
                };
            }


            var res = await _asistenciaRepositorio.TomarAsistencia(matricula, idActividad);

            if (res.Resultado)
            {
                var alumno = alumnoExist.Entidad;
                var usuarioExist = await _usuarioRepositorio.ObtenerUsuarioPorId(alumno.IdUsuario);
                if(!usuarioExist.Resultado || usuarioExist.Entidad == null)
                {
                    return new ResultadoAcciones<E_Asistencia>()
                    {
                        Resultado = false,
                        Mensajes = { "El alumno no esta asociado a un usuario"}
                    };
                }

                var usuario = usuarioExist.Entidad;
                var actividad = actividadExist.Entidad;

                if (await EnviarCorreo(usuario.Correo,actividad.NombreActividad,actividad.DatosPonente))
                {
                    Console.WriteLine("\ncorreo enviado correctamente\n");
                }
            }

            return res;
        }

public async Task<bool> EnviarCorreo(string correoDest, string nombreActividad, string datosPonente)
{
    try
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_config["Email:UserName"]));
        email.To.Add(MailboxAddress.Parse(correoDest));
        email.Subject = $"Asistencia en hora universitaria {nombreActividad}";

        // Build the HTML email body
        string emailBody = $@"
        <!DOCTYPE html>
        <html lang='en'>
        <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            <title>Asistencia Registrada</title>
            <style>
                body {{
                    font-family: Arial, sans-serif;
                    background-color: #f4f4f4;
                    margin: 0;
                    padding: 0;
                }}
                .container {{
                    max-width: 600px;
                    margin: 20px auto;
                    background-color: #fff;
                    padding: 20px;
                    border-radius: 5px;
                    box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
                }}
                .header {{
                    text-align: center;
                    padding-bottom: 20px;
                    border-bottom: 1px solid #ddd;
                }}
                .header img {{
                    max-width: 200px; /* Adjust as needed */
                    height: auto;
                }}
                .content {{
                    padding-top: 20px;
                }}
                .footer {{
                    text-align: center;
                    padding-top: 20px;
                    font-size: 0.8em;
                    color: #777;
                }}
            </style>
        </head>
        <body>
            <div class='container'>                <div class='header'>
                    <img src='https://image.pngaaa.com/376/3770376-middle.png' alt='Logo FIAD' />
                    <img src='https://comunicacioninstitucional.uabc.mx/wp-content/uploads/2024/03/escudo-actualizado-2022-w1000px-751x1024.png' alt='Logo UABC' />
                    <h1>FIAD - Facultad de Ingeniería y Arquitectura</h1>
                    <h2>Asistencia Registrada</h2>
                </div>
                <div class='content'>
                    <p>Estimado/a, </p>
                    <p>Su asistencia ha sido registrada correctamente en la actividad <strong>{nombreActividad}</strong>.</p>
                    <p><strong>Datos del ponente:</strong></p>
                    <p>{datosPonente.Replace("\n", "<br />")}</p>
                </div>
                <div class='footer'>
                    <p>Gracias por su participación.</p>
                </div>
            </div>
        </body>
        </html>";

        email.Body = new TextPart(TextFormat.Html) { Text = emailBody };

        using var smtp = new SmtpClient();
        smtp.Connect(_config["Email:Host"], Convert.ToInt32(_config["Email:Port"]), SecureSocketOptions.StartTls);
        smtp.Authenticate(_config["Email:UserName"], _config["Email:PassWord"]);
        smtp.Send(email);
        smtp.Disconnect(true);

        return true;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al enviar correo: {ex.Message}");
        return false;
    }
}
    }
}
