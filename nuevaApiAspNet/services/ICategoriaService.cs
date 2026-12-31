using Microsoft.AspNetCore.Mvc;
using nuevaApiAspNet.DTOs;
using nuevaApiAspNet.models;

namespace nuevaApiAspNet.services
{
    public interface ICategoriaService
    {
        public Task<Categoria> AgregarCategoria(CategoriaDto categoria);
        public Task<IEnumerable<Categoria>> getCategorias();
        public Task<int> getCategoria(string subcategoria);
    }
}
