using System.ComponentModel.DataAnnotations;

namespace Solucoes.Models
{
    public class Produto
    {
        public int ProdutoId { get; set; }

        [Required]
        public string Nome { get; set; }
        public int Quantidade { get; set; }
        public decimal Preco { get; set; }
    }
}
