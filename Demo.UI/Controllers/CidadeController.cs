using System.Web.Mvc;
using Demo.Aplicacao;
using Demo.Dominio.Interfaces.Infra;

namespace DemoMVC.Controllers
{
    public class CidadeController : Controller
    {
        private readonly IServicoDeAplicacaoDeCidade _servicoDeAplicacaoDeCidade;

        public CidadeController(IServicoDeAplicacaoDeCidade servicoDeAplicacaoDeCidade)
        {
            _servicoDeAplicacaoDeCidade = servicoDeAplicacaoDeCidade;
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult RecuperarCidadePorId(int idDaCidade)
        {
            var cidade = _servicoDeAplicacaoDeCidade.RecuperarCidadePorId(idDaCidade);
            if (cidade == null)
            {
                return new EmptyResult();
            }
            return Json(cidade.Nome);
        }
    }
}