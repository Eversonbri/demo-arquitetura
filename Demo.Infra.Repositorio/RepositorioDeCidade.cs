using System.Collections.Generic;
using System.Linq;
using Demo.Dominio;
using Demo.Dominio.Interfaces.Repositorio;

namespace Demo.Infra.Repositorio
{
    public class RepositorioDeCidade : RepositorioBase<Cidade>, IRepositorioDeCidade
    {
        #region IRepositorioDeCidade Members

        public IList<Cidade> RecuperarPorUF(string uf)
        {
            return entidades.Cidades
                .Where(c => c.UF == uf)
                .ToList();
        }

        #endregion
    }
}