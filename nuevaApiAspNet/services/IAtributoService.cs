using nuevaApiAspNet.DTOs;
using nuevaApiAspNet.models;

namespace nuevaApiAspNet.services
{
    public interface IAtributoService
    {
        public Task<IEnumerable<Atributo>> addAtributo(string[] attr);
        public Task<IEnumerable<Valor>> addValor(ValorDto[] valorDto);
    }
}
