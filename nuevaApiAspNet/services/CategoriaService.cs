using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nuevaApiAspNet.DTOs;
using nuevaApiAspNet.models;

namespace nuevaApiAspNet.services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly GeneralContext _categorias;
        public CategoriaService(GeneralContext categorias) => _categorias = categorias;
        public async Task<Categoria> AgregarCategoria(CategoriaDto categoria)
        {
            var category = new Categoria
            {
                nombre = categoria.nombre,
                subcategoria = categoria.subcategoria,
                descripcion = categoria.descripcion
            };
            this._categorias.Categorias.Add(category);
            await this._categorias.SaveChangesAsync();
            return category;
        }
        public async Task<IEnumerable<Categoria>> getCategorias() => await this._categorias.Categorias.ToListAsync();
        public async Task<int> getCategoria(string subcategoria)
        {
            var result = await _categorias.Categorias.Where(x => x.subcategoria == subcategoria).FirstOrDefaultAsync();
            return result.Id;
        }
    }
}
