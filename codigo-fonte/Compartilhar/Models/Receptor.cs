using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; 
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Compartilhar.Models;

[Table("TabelaReceptores")]
[Index(nameof(Email), IsUnique = true)]
    public class Receptor : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do receptor é obrigatório.")]
    [StringLength(120, ErrorMessage = "O nome do receptor deve ter no máximo 120 caracteres.")]
    public string Nome { get; set; } = string.Empty; 
    

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    //[DataType(DataType.EmailAddress)]
    [EmailAddress(ErrorMessage = "O e-mail fornecido não é válido.")]
    [StringLength(256, ErrorMessage = "O e-mail deve ter no máximo 256 caracteres.")]
    public string Email { get; set; } = string.Empty;

    //[DataType(DataType.PhoneNumber)]
    [Phone(ErrorMessage = "Informe um telefone válido.")]
    [StringLength(20, ErrorMessage = "O telefone é muito longo.")]
    public string? Telefone { get; set; }


    [Required(ErrorMessage = "O endereço é obrigatório.")]
    [StringLength(150, ErrorMessage = "O endereço deve ter no máximo 150 caracteres.")]
    public string Endereco { get; set; } = string.Empty;


    [Required(ErrorMessage = "O bairro é obrigatório.")]
    [StringLength(100, ErrorMessage = "O bairro deve ter no máximo 100 caracteres.")]
    public string Bairro { get; set; } = string.Empty;


    [Required(ErrorMessage = "A cidade é obrigatória.")]
    [StringLength(80, ErrorMessage = "A cidade deve ter no máximo 80 caracteres.")]
    public string Cidade { get; set; } = string.Empty;


    [Required(ErrorMessage = "A senha é obrigatória.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    public string Senha { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {

        yield break;
    }

    public ICollection<Doacao> Doacoes { get; set; } = new List<Doacao>();
}
