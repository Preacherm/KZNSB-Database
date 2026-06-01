using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Enums
{
    public enum ReferralStatus
    {
        Pending = 1,
        Accepted = 2,
        Rejected = 3,
        InProgress = 4,
        Completed = 5,
        Cancelled = 6,
        OnWaitingList = 7
    }
}
