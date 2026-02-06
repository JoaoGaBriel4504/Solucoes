using System.Data;

namespace Solucoes.Models
{
    public class Emprestimo
    {
        public int EmprestimoId { get; set; }
        public string NomePessoa { get; set; }
        public DateTime DataEmprestimo { get; set; }

        // Chave
        public int LivroId { get; set; }
        public Livro? Livro { get; set; }
    }
}
