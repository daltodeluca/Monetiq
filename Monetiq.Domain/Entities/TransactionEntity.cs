using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Monetiq.Domain.Entities;

public class TransactionEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [ForeignKey("User")]
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    [Required(ErrorMessage = "Tipo é obrigatório")]
    [RegularExpression("Income|Expense|Transfer", ErrorMessage = "Tipo inválido")]
    public string Type { get; set; } = null!; // "Income", "Expense", "Transfer"

    [Required(ErrorMessage = "Categoria é obrigatória")]
    [MinLength(1, ErrorMessage = "Categoria não pode estar vazia")]
    [StringLength(50)]
    public string Category { get; set; } = null!;

    [Required(ErrorMessage = "Valor é obrigatório")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Valor deve ser maior que 0")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Value { get; set; }

    [Required(ErrorMessage = "Data é obrigatória")]
    public DateTime Date { get; set; }

    [StringLength(250)]
    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }
}