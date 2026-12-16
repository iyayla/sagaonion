namespace SagaOnion.Stock.Api.Repositories;

public class Stock
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public int Count { get; set; }
}
