using TechPCStore.Models;

namespace TechPCStore.Utils
{
    public static class SesionActual
    {
        public static Usuario UsuarioActual { get; set; }

        public static bool EsAdministrador()
        {
            return UsuarioActual != null && UsuarioActual.Rol == "Administrador";
        }

        public static bool EsVendedor()
        {
            return UsuarioActual != null && UsuarioActual.Rol == "Vendedor";
        }

        public static void CerrarSesion()
        {
            UsuarioActual = null;
        }
    }
}