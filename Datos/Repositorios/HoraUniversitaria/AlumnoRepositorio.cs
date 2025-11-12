using Datos.IRepositorios.HoraUniversitaria;
using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Repositorios.HoraUniversitaria
{
    public class AlumnoRepositorio(D_ContextoBD contextoBD) : IAlumnoRepositorio
    {
        private readonly D_ContextoBD _contextoBD = contextoBD;
        public async Task<ResultadoAcciones<E_Alumno>> ObtenerAlumnoPorMatricula(string matricula)
        {
            try
            {
                var alumno = await _contextoBD.Alumnos
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Matricula == matricula);

                if (alumno == null)
                {
                    return new ResultadoAcciones<E_Alumno>
                    {
                        Resultado = false,
                        Mensajes = { $"No se encontró el alumno con la matricula: {matricula}." }
                    };
                }

                return new ResultadoAcciones<E_Alumno>
                {
                    Entidad = alumno,
                    Resultado = true
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<E_Alumno>
                {
                    Resultado = false,
                    Mensajes = { "Error al obtener el alumno: " + ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<E_Alumno>> ObtenerAlumnoPorIdUsuario(int idUsuario)
        {
            try
            {
                var alumno = await _contextoBD.Alumnos
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.IdUsuario == idUsuario);

                if (alumno == null)
                {
                    return new ResultadoAcciones<E_Alumno>
                    {
                        Resultado = false,
                        Mensajes = { $"No se encontró el alumno con el IdUsuario: {idUsuario}." }
                    };
                }

                return new ResultadoAcciones<E_Alumno>
                {
                    Entidad = alumno,
                    Resultado = true
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<E_Alumno>
                {
                    Resultado = false,
                    Mensajes = { "Error al obtener el alumno: " + ex.Message }
                };
            }
        }

        public async Task<IEnumerable<E_Alumno>> ListarAlumnosPorIds(List<int> idAlumnos)
        {
            return await _contextoBD.Alumnos
                .Where(a => idAlumnos.Contains(a.IdAlumno))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
