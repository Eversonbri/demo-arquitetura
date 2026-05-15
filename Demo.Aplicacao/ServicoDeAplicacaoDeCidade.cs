using Demo.Dominio;
using Demo.Dominio.Interfaces.Repositorio;

namespace Demo.Aplicacao
{
    public class ServicoDeAplicacaoDeCidade : ServicoDeAplicacaoBase, IServicoDeAplicacaoDeCidade
    {
        private readonly IRepositorioDeCidade _repositorioDeCidade;

        public ServicoDeAplicacaoDeCidade(IRepositorioDeCidade repositorioDeCidade)
        {
            _repositorioDeCidade = repositorioDeCidade;
        }

        #region IServicoDeAplicacaoDeCidade Members

        public Cidade RecuperarCidadePorId(int id)
        {
            return _repositorioDeCidade.RecuperarPorId(id);
        }

        #endregion
    }
}