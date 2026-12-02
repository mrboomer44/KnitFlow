using System;
using System.Collections.Generic;

namespace KnitFlow_Api.Entities;

public partial class BagComponent
{
    public long BagComponentId { get; set; }

    public long BagId { get; set; }

    public long ProductComponentId { get; set; }

    public int PlannedQty { get; set; }

    public int? ActualQty { get; set; }

    public string Status { get; set; } = null!;

    public long? OperatorId { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public virtual Bag Bag { get; set; } = null!;

    public virtual User? Operator { get; set; }

    public virtual ProductComponent ProductComponent { get; set; } = null!;
}
