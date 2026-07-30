using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Compartilhar.Models
{
    [Table("TabelaDoacoes")]
    public class Doacao
    {
        [Key]
        public int DoacaoId { get; set; }

        [Required]
        public int DoadorId { get; set; }

        [ForeignKey("DoadorId")]
        [ValidateNever]
        public Doador Doador { get; set; }

        public int? ReceptorId { get; set; }  //coloquei nullable pois a doação inicia com id receptor nulo
        [ForeignKey("ReceptorId")]
        [ValidateNever]
        public Receptor Receptor { get; set; }
        

        [Required(ErrorMessage = "Selecione uma categoria.")]
        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]
        [Display(Name = "Categoria")]
        [ValidateNever]
        public Categoria Categoria { get; set; }

        [Display(Name = "Tipo de Estabelecimento")]
        public TipoEstabelecimento TipoEstabelecimento { get; set; }

        [Required, StringLength(120)]
        [Display(Name = "Título da Doação")]
        public string Titulo { get; set; } = string.Empty;

        [Required, StringLength(1000)]
        [Display(Name = "Descrição")]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Informe uma quantidade válida.")]
        [Display(Name = "Quantidade/Itens")]
        public double Quantidade { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Data de Expiração")]
        [DataType(DataType.Date)]
        public DateTime DataExpiracao { get; set; } = DateTime.Today;

        [Display(Name = "Status da Doação")]
        public Status Status { get; set; } = Status.Ativa;

        // 🔹 Campos específicos para categoria Roupa
        [Display(Name = "Tamanho")]
        public Tamanho? Tamanho { get; set; }

        [Display(Name = "Gênero")]
        public Genero? Genero { get; set; }

        [Display(Name = "Faixa Etária")]
        public FaixaEtaria? FaixaEtaria { get; set; }

        // Nova propriedade para armazenar imagem
        [Display(Name = "Imagem")]
        public byte[]? ImagemDados { get; set; }

        [Display(Name = "Tipo da Imagem")]
        public string? ImagemTipo { get; set; }


        // 🔹 Campos específicos para categoria Alimento
        [Display(Name = "Unidade de Medida (se Alimento)")]
        public UnidadeMedida? UnidadeMedida { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data de Validade (se Alimento)")]
        public DateTime? Validade { get; set; }

        public string? CodigoRetirada { get; set; }

    }

    public enum Status
    {
        Ativa,
        Agendada,
        Retirada,
        Expirada,
        Cancelada
    }
    public enum TipoEstabelecimento
    {
        Padaria = 1,
        Mercado = 2,
        Restaurante = 3,
        Roupas = 4,
    }

    public enum Tamanho
    {
        PP = 1,
        P = 2,
        M = 3,
        G = 4,
        GG = 5
    }
    public enum Genero
    {
        Masculino = 1,
        Feminino = 2
    }
    public enum FaixaEtaria
    {
        [Display(Name = "Infantil")]
        Infantil = 1,
        [Display(Name = "Infanto-juvenil")]
        InfantoJuvenil = 2,
        [Display(Name = "Adulto")]
        Adulto = 3
    }
    public enum UnidadeMedida
    {
        Unidade = 1,
        Quilograma = 2,
        Grama = 3,
        Litro = 4,
        Mililitro = 5,
        Pacote = 6,
        Caixa = 7,
        Fardo = 8
    }
}
