using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Compartilhar.Models
{
    [Table("TabelaDoadores")]
    [Index(nameof(Email), IsUnique = true)]
    [Index(nameof(CNPJ), IsUnique = true)]
    public class Doador
    {
        public int Id { get; set; } // AQUI DEVO DEFINIR COM DATAANNOTATION QUE É KEY?SIM.. ACREDITO

        [Required(ErrorMessage = "O nome do estabelecimento é obrigatório.")]
        [StringLength(120, ErrorMessage = "O nome do estabelecimento deve ter no máximo 120 caracteres.")]
        public string NomeEstabelecimento { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        //[DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "O e-mail fornecido não é válido.")]
        [StringLength(256, ErrorMessage = "O e-mail deve ter no máximo 256 caracteres.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CNPJ é obrigatório.")]
        [StringLength(18, ErrorMessage = "O CNPJ deve ter no máximo 18 caracteres.")]
        [RegularExpression(@"^(\d{2}\.\d{3}\.\d{3}/\d{4}-\d{2}|\d{14})$", ErrorMessage = "Informe um CNPJ válido (formato 00.000.000/0000-00 ou 14 dígitos).")]
        public string CNPJ { get; set; } = string.Empty;

        //[DataType(DataType.PhoneNumber)]
        [Phone(ErrorMessage = "Informe um telefone válido.")]
        [StringLength(20, ErrorMessage = "O telefone é muito longo.")]
        public string? Telefone { get; set; }

        [Required(ErrorMessage = "O endereço é obrigatório.")]
        [StringLength(150, ErrorMessage = "O endereço deve ter no máximo 150 caracteres.")]
        public string Endereco { get; set; } = string.Empty;

        [StringLength(80)]
        public string? Bairro { get; set; }

        [Required(ErrorMessage = "A cidade é obrigatória.")]
        [StringLength(80)]
        public string Cidade { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
        public string Senha { get; set; } = string.Empty;

        [DataType(DataType.MultilineText)]
        [StringLength(200, ErrorMessage = "A descrição deve ter no máximo 200 caracteres.")]
        public string? Descricao { get; set; }

        [Required(ErrorMessage = "O horário de abertura é obrigatório.")]
        [DataType(DataType.Time)]
        public TimeSpan HorarioAbertura { get; set; }

        [Required(ErrorMessage = "O horário de fechamento é obrigatório.")]
        [DataType(DataType.Time)]
        public TimeSpan HorarioFechamento { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (HorarioFechamento <= HorarioAbertura)
            {
                yield return new ValidationResult(
                    "O horário de fechamento deve ser maior que o horário de abertura.",
                    new[] { nameof(HorarioFechamento), nameof(HorarioAbertura) }
                );
            }
        }

        public ICollection<Doacao> Doacoes { get; set; } = new List<Doacao>();
    }
}
