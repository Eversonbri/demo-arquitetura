using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Models
{
    public class CidadeViewModel
    {
        [DisplayName("Nome da cidade:")]
        [Required(ErrorMessage = "Campo nome é obrigatório")]
        [StringLength(100, ErrorMessage = "Nome muito grande")]
        public string Nome { get; set; }

        [DisplayName("UF:")]
        [Required(ErrorMessage = "Campo UF é obrigatório")]
        [StringLength(2, ErrorMessage = "UF deve ter 2 caracteres")]
        public string UF { get; set; }
    }
}