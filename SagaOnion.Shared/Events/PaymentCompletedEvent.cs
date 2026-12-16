using MassTransit;
using SagaOnion.Shared.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace SagaOnion.Shared.Events;

public class PaymentCompletedEvent(Guid correlationId) : CorrelatedBy<Guid>
{
    public Guid CorrelationId { get; } = correlationId;
}