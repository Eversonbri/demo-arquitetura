using System.Collections.Generic;

namespace Demo.Dominio.Interfaces.Repositorio
{
    public interface IRepositorioDeCidade : IRepositorioBase<Cidade>
    {
        IList<Cidade> RecuperarPorUF(string uf);
    }
}