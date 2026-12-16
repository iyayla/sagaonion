using SagaOnion.Order.Domain.Enums;

namespace SagaOnion.Order.Domain.Entities;

public class Order: BaseEntity
{
    public Address Address { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = [];

    public OrderStatuses OrderStatus { get; set; }

    public string? FailMessage { get; set; }
}
