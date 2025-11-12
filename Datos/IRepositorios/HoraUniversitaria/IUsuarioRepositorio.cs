using Entidades.Generales;
using Entidades.Modelos.HoraUniversitaria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.IRepositorios.HoraUniversitaria
{
    public interface IUsuarioRepositorio
    {
        public Task<IEnumerable<E_Usuario>> ListarDocentes();
        public Task<ResultadoAcciones<E_Usuario>> ObtenerUsuarioPorId(int idUsuario);
        public Task<ResultadoAcciones<E_Usuario>> Login(string correo, string contraseña);
        Task<ResultadoAcciones<E_Usuario>> ActualizarUsuario(E_Usuario usuarioActualizado);
        Task<ResultadoAcciones<E_Usuario>> ObtenerUsuarioPorCorreo(string correo);
    }
}


