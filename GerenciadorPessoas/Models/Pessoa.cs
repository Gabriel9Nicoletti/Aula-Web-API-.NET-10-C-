using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorPessoas.Models
{
    [Table("Pessoas")]
    public class Pessoa
    {
        [Key]
        [Column("pessoa_id")]
        public int PessoaId { get; set; }

        [Column("pessoa_nome")]
        [Required]
        [MaxLength(150)]
        public string PessoaNome { get; set; } = string.Empty;

        [Column("pessoa_dt_nasc")]
        [Required]
        public DateTime PessoaDtNasc { get; set; }

        [Column("pessoa_cpf")]
        [Required]
        [MaxLength(11)]
        public string PessoaCpf { get; set; } = string.Empty;

        [Column("pessoa_email")]
        [Required]
        [MaxLength(150)]
        public string PessoaEmail { get; set; } = string.Empty;
    }
}