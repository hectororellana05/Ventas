using nuevaApiAspNet.models;

namespace nuevaApiAspNet.DTOs
{
    public class addValorDto
    {
        private Atributo[]? atributos;

        public Atributo[]? Atributos { get => atributos; set => atributos = value; }
        private string[]? valores;
        public string[]? Valores { get => valores; set => valores = value; }
    }
}
