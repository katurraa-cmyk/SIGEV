using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using SIGEV.Models;

namespace SIGEV.Helpers
{
    public static class SesionHelper
    {
        public static void SetUsuarioLogueado(this ISession session, Usuario usuario)
        {
            session.SetString("UsuarioLogueado", JsonConvert.SerializeObject(usuario));
        }
        
        public static Usuario? GetUsuarioLogueado(this ISession session)
        {
            var usuarioJson = session.GetString("UsuarioLogueado");
            return usuarioJson == null ? null : JsonConvert.DeserializeObject<Usuario>(usuarioJson);
        }
    }
}