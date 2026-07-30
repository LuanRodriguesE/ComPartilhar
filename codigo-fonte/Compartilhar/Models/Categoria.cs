using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Compartilhar.Models
{
    public enum TipoCategoria
    {
        Generica = 0,
        Alimento = 1,
        Roupa = 2
    }

    [Table("TabelaCategorias")]
    public class Categoria
    {
        [Key]
        public int CategoriaId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Categoria")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Tipo da Categoria")]
        public TipoCategoria Tipo { get; set; }
    }
}
