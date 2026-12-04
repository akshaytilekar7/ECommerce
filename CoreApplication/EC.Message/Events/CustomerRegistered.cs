using System;
using System.Collections.Generic;
using System.Text;

namespace EC.Message.Events;

public class CustomerRegistered
{
    public Guid CustomerId { get; set; }

    // Saga key. Same value as CustomerId, as you did with CaseId.
    public Guid CorrelationId { get; set; }

    public DateTime RegisteredAtUtc { get; set; }
}