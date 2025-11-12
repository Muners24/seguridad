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
    public class UsuarioRepositorio(D_ContextoBD contextoBD) : IUsuarioRepositorio
    {
        private readonly D_ContextoBD _contextoBD = contextoBD;

        private const string Docente = "Docente";
        private const string Administrador = "Administrador";
        private const string Alumno = "Alumno";
        public async Task<IEnumerable<E_Usuario>> ListarDocentes()
        {
            return await _contextoBD.Usuarios
                .Include(u => u.Rol)
                .AsNoTracking()
                .Where(u => u.Rol.Nombre == Docente)
                .OrderBy(u => u.Nombre)
                .ToListAsync(); 
        }

        public async Task<ResultadoAcciones<E_Usuario>> ObtenerUsuarioPorId(int idUsuario)
        {
            try
            {
                var usuario = await _contextoBD.Usuarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.IdUsuario == idUsuario);

                if (usuario == null)
                {
                    return new ResultadoAcciones<E_Usuario>
                    {
                        Resultado = false,
                        Mensajes = { $"No se encontró el usuario con la ID: {idUsuario}." }
                    };
                }

                return new ResultadoAcciones<E_Usuario>
                {
                    Entidad = usuario,
                    Resultado = true
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<E_Usuario>
                {
                    Resultado = false,
                    Mensajes = { "Error al obtener el alumno: " + ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<E_Usuario>> ObtenerUsuarioPorCorreo(string correo)
        {
            try
            {
                var usuario = await _contextoBD.Usuarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Correo == correo);

                if (usuario == null)
                {
                    return new ResultadoAcciones<E_Usuario>
                    {
                        Resultado = false,
                        Mensajes = { $"No se encontró el usuario con el correo: {correo}." }
                    };
                }

                return new ResultadoAcciones<E_Usuario>
                {
                    Entidad = usuario,
                    Resultado = true
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<E_Usuario>
                {
                    Resultado = false,
                    Mensajes = { "Error al obtener el alumno: " + ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<E_Usuario>> Login(string correo, string contraseña)
        {
            try
            {
                var usuario = await _contextoBD.Usuarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Correo == correo && u.Contraseña == contraseña);

                if (usuario == null)
                {
                    return new ResultadoAcciones<E_Usuario>
                    {
                        Resultado = false,
                        Mensajes = { "Correo o contraseña incorrectos." }
                    };
                }

                return new ResultadoAcciones<E_Usuario>
                {
                    Entidad = usuario,
                    Resultado = true
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<E_Usuario>
                {
                    Resultado = false,
                    Mensajes = { "Error al iniciar sesión: " + ex.Message }
                };
            }
        }

        public async Task<ResultadoAcciones<E_Usuario>> ActualizarUsuario(E_Usuario usuarioActualizado)
        {
            try
            {
                //Vulnerabilidad: se marca todo el objeto como modificado
                _contextoBD.Entry(usuarioActualizado).State = EntityState.Modified;
                await _contextoBD.SaveChangesAsync();

                return new ResultadoAcciones<E_Usuario>
                {
                    Resultado = true,
                    Entidad = usuarioActualizado,
                    Mensajes = { "Usuario actualizado correctamente." }
                };
            }
            catch (Exception ex)
            {
                return new ResultadoAcciones<E_Usuario>
                {
                    Resultado = false,
                    Mensajes = { "Error al actualizar el usuario: " + ex.Message }
                };
            }
        }
    }
}
