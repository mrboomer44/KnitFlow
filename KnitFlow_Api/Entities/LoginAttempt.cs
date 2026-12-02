using System;
using System.Collections.Generic;

namespace KnitFlow_Api.Entities;

public partial class LoginAttempt
{
    public long AttemptId { get; set; }

    public string IpAddress { get; set; } = null!;

    public string? LastUserName { get; set; }

    public int FailedCount { get; set; }

    public DateTime LastAttemptAt { get; set; }

    public DateTime? BannedUntil { get; set; }
}
