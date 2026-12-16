namespace SagaOnion.Order.Domain.Entities;

public class Address
{
    public string Line { get; set; } = default!;
    public string Province { get; set; } = default!;
    public string District { get; set; } = default!;
}
