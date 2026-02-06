using System.ComponentModel.DataAnnotations;

namespace Solucoes.Models
{
    public class Tarefa
    {
        public int TarefaId { get; set; }

        [Required(ErrorMessage = "O nome é obrigatorio")]
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public bool Concluida { get; set; }

    }
}
