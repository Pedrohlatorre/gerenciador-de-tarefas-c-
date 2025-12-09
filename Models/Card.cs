using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorDeTarefas.Models
{
    public class Card
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "O título do cartão é obrigatório.")]
        public string Titulo { get; set; }
        public string? Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        [Required]
        public int Posicao { get; set; }
        public List<Etiqueta> Etiquetas { get; set; } = new List<Etiqueta>();
        public int ListaId { get; set; }
        [ForeignKey("ListaId")]
        public List List { get; set; }

    }
}
