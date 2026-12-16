using System;
using System.Collections.Generic;
using System.Text;

namespace SagaOnion.Shared.Messages;

public class StockRollbackMessage
{
    public List<OrderItemMessage> OrderItems { get; set; } = [];
}