using MassTransit;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SagaOnion.SagaWorker.StateMachine.Repositories;

public class OrderStateInstance : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }

    public string CurrentState { get; set; } = string.Empty;

    public Guid OrderId { get; set; }

    public string CardName { get; set; } = string.Empty;

    public string CardNumber { get; set; } = string.Empty;

    public string Expiration { get; set; } = string.Empty;

    public string CVV { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    public DateTime CreatedDate { get; set; }

    public override string ToString()
    {
        var properties = GetType().GetProperties();

        var sb = new StringBuilder();

        properties.ToList().ForEach(p =>
        {
            var value = p.GetValue(this, null);
            sb.AppendLine($"{p.Name}:{value}");
        });

        sb.AppendLine("----------");
        return sb.ToString();
    }
}
