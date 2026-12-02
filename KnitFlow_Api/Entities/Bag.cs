using System;
using System.Collections.Generic;

namespace KnitFlow_Api.Entities;

public partial class Bag
{
    public long BagId { get; set; }

    public long DistributionId { get; set; }

    public int BagNo { get; set; }

    public int PlannedQty { get; set; }

    public int? ActualQty { get; set; }

    public string Status { get; set; } = null!;

    public string? DeviationNote { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public long? CompletedBy { get; set; }

    public virtual ICollection<BagComponent> BagComponents { get; set; } = new List<BagComponent>();

    public virtual User? CompletedByNavigation { get; set; }

    public virtual Distribution Distribution { get; set; } = null!;

    public virtual ICollection<Log> Logs { get; set; } = new List<Log>();
}
