using System;
namespace Demo.Aplicacao
{
    public interface IServicoDeAplicacaoDeCidade
    {
        Demo.Dominio.Cidade RecuperarCidadePorId(int id);
    }
}