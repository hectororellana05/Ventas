using Microsoft.EntityFrameworkCore;
using nuevaApiAspNet.DTOs;
using nuevaApiAspNet.models;
using System.Linq;

namespace nuevaApiAspNet.services
{
    public class AtributoService : IAtributoService
    {
        private readonly GeneralContext _generalContext;
        public AtributoService(GeneralContext generalContext) => _generalContext = generalContext;
        public async Task<IEnumerable<Atributo>> addAtributo(Atributo[] attr)
        {
            var comunes = await _generalContext.Atributos.Where(x => attr.Select(y => y.nombre).Contains(x.nombre)).ToListAsync();
            var Atribs = new List<Atributo>();
            var nuevos = attr.ToList().Where(y => comunes.Select(x => x.nombre).Contains(y.nombre) == false).ToList();
            Console.WriteLine(nuevos.Count.ToString());
            if (nuevos.Count() > 0)
            {
                Atribs = nuevos.Select(x => new Atributo
                {
                    nombre = x.nombre,
                    tipoDato = x.tipoDato
                }).ToList();
                await _generalContext.Atributos.AddRangeAsync(Atribs);
                await _generalContext.SaveChangesAsync();
            }
            var vals = comunes.Concat(Atribs).ToList();
            var dictionary = vals.ToDictionary(x => x.nombre, x => x);
            var finals = attr.ToList().Select(x => dictionary[x.nombre]).ToList();
            return finals;
        }
        public async Task<IEnumerable<Valor>> addValor(ValorDto[] valores)
        {
            var fks = valores.ToList().Select(x => x.AtributoId);
            var oldValues = await _generalContext.Valores.AsNoTracking().Where(x => fks.Contains(x.idAtributo)).ToListAsync();
            var elements = valores.Select(p => (p.valorAtributo, p.AtributoId)).ToList();
            //pregunta si esta fuera del grupo de los comunes identificados y no los comunes de toda la base
            var commons = oldValues.Where(x => elements.Contains((x.valorAtributo, x.idAtributo))).ToList();
            var nuevos = valores.ToList().Where(x => commons.Select(x => (x.idAtributo, x.valorAtributo)).ToList().Contains((x.AtributoId, x.valorAtributo)) == false).ToList();
            //valores listos para insertar
            var listos = nuevos.Select(x => new Valor
            {
                valorAtributo = x.valorAtributo,
                idAtributo = x.AtributoId
            }).ToList();
            if (nuevos.Count > 0)
            {
                await _generalContext.Valores.AddRangeAsync(listos);
                await _generalContext.SaveChangesAsync();
            }
            var mixed = commons.ToList().Concat(listos).ToList();
            var diccionario = mixed.ToDictionary(x => (x.idAtributo, x.valorAtributo), x => x);
            var finals = valores.Select(x => diccionario[(x.AtributoId, x.valorAtributo)]).ToList();
            return finals;
        }
    }
}
