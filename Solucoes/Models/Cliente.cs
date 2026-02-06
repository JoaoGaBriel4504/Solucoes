using System.ComponentModel.DataAnnotations;

namespace Solucoes.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }

        [Required]
        public string Nome { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }

    }
}
