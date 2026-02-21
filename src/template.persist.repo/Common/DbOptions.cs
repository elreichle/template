using System;
using System.Collections.Generic;
using System.Text;

namespace template.persist.repo.Common;

public sealed class DbOptions
{
    public int CommandTimeoutSeconds { get; set; } = 30;
}