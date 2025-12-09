using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeTarefas.Models
{
    public class Etiqueta
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "O nome da etiqueta é obrigatório.")]
        public string Nome { get; set; }
        public string Cor { get; set; }
        public List<Card> Cartoes { get; set; } = new List<Card>();
    }
}
