using Microsoft.EntityFrameworkCore;

using nuevaApiAspNet.models;
namespace nuevaApiAspNet.services
{
    public class UsuarioService : IUsuarioService
    {
        public UsuarioService() { }
        public async Task<bool> encontrar(usuario user)
        {
            return true;
        }
    }
}
