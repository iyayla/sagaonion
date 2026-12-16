using System.ComponentModel.DataAnnotations.Schema;

namespace SagaOnion.Order.Domain.Entities;

public class OrderItem : BaseEntity
{
    public Guid ProductId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public int Count { get; set; }

    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
}
