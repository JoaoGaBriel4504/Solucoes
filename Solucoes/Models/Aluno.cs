using System.ComponentModel.DataAnnotations;

namespace Solucoes.Models
{
    public class Aluno
    {
        public int AlunoId { get; set; }

        [Required]
        public string Nome { get; set; }
        public double Nota1 { get; set; }
        public double Nota2 { get; set; }
        public double Media { get; set; }
    }
}
