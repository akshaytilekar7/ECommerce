using System;
using System.Collections.Generic;
using System.Text;

namespace EC.Message.Commands;

public class VerifyCustomerIdsCommand
{
    public Guid CustomerId { get; set; }

    public Guid CorrelationId { get; set; }
}