using nuevaApiAspNet.models;

namespace nuevaApiAspNet.services
{
    public interface IUsuarioService
    {
        public Task<bool> encontrar(usuario usuario);
    }
}
