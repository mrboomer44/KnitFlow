using System;
using System.Collections.Generic;

namespace KnitFlow_Api.Entities;

public partial class Distribution
{
    public long DistributionId { get; set; }

    public string Color { get; set; } = null!;

    public int BatchNo { get; set; }

    public string Size { get; set; } = null!;

    public int PlannedQty { get; set; }

    public long OrderId { get; set; }

    public virtual ICollection<Bag> Bags { get; set; } = new List<Bag>();

    public virtual Order Order { get; set; } = null!;
}
