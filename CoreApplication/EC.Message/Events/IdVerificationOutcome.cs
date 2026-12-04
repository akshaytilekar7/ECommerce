using System;
using System.Collections.Generic;
using System.Text;

namespace EC.Message.Events;

public enum IdVerificationOutcome
{
    Verified = 1,
    Rejected = 2,
    Inconclusive = 3
}