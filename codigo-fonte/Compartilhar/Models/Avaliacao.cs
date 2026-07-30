using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Compartilhar.Models
{
    [Table("TabelaAvaliacoes")]
    public class Avaliacao
    {
        [Key]
        public int Id { get; set; }
        public int DoadorId { get; set; }
        [ForeignKey("DoadorId")]         
        public required Doador Doador { get; set; }

        public int ReceptorId { get; set; }
        [ForeignKey("ReceptorId")]
        public required Receptor Receptor { get; set; }

        [Required]
        public decimal Nota { get; set; }

        [Required(ErrorMessage ="Obrigatório")]
        [Display(Name = "Comentário")]
        public required string Comentario { get; set; }
        [Display(Name = "Título")]
        [Required(ErrorMessage = "Obrigatório")]
        public required string Titulo { get; set; }
        [Display(Name = "Data de Avaliação")]
        [Required(ErrorMessage = "Obrigatório")]
        public DateTime DataAvaliacao { get; set; }

    }
}
