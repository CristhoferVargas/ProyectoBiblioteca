using ProyectoBiblioteca.Data;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Negocio
{
    public enum ResultadoLogin
    {
        Correcto,
        UsuarioIncorrecto,
        ContrasenaIncorrecta
    }

    public enum ResultadoAltaCuenta
    {
        Creada,
        CuentaExistente
    }

    public static class CuentaServicio
    {
        public static bool HayAdministrador() { return CuentasRepositorio.HayAdministrador(); }
        public static bool CrearAdministrador(string usuario, string password) { return CuentasRepositorio.CrearAdministrador(usuario, password); }
        public static string NormalizarCedula(string cedula) { return CuentasRepositorio.NormalizarCedula(cedula); }

        public static ResultadoAltaCuenta CrearCuentaUsuario(CrearCuentaUsuarioModel modelo)
        {
            return CuentasRepositorio.CrearCuentaUsuario(modelo) == ResultadoCrearCuentaUsuario.CuentaExistente
                ? ResultadoAltaCuenta.CuentaExistente
                : ResultadoAltaCuenta.Creada;
        }

        public static ResultadoLogin ValidarCredenciales(string usuario, string password, out string rol)
        {
            var resultado = CuentasRepositorio.ValidarCredenciales(usuario, password, out rol);
            switch (resultado)
            {
                case ResultadoValidacionLogin.UsuarioIncorrecto: return ResultadoLogin.UsuarioIncorrecto;
                case ResultadoValidacionLogin.ContrasenaIncorrecta: return ResultadoLogin.ContrasenaIncorrecta;
                default: return ResultadoLogin.Correcto;
            }
        }
    }
}
