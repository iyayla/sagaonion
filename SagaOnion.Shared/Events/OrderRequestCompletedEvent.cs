namespace SagaOnion.Shared.Events;

public class OrderRequestCompletedEvent
{
    public Guid OrderId { get; set; }
}
