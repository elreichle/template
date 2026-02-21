using System;
using System.Collections.Generic;
using System.Text;

namespace template.domain.Common;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
