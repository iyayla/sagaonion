namespace SagaOnion.Shared.Events;

public class OrderRequestFailedEvent
{
    public Guid OrderId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
