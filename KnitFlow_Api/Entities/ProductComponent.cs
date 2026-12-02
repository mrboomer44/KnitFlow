using System;
using System.Collections.Generic;

namespace KnitFlow_Api.Entities;

public partial class ProductComponent
{
    public long ProductComponentsId { get; set; }

    public string ComponentName { get; set; } = null!;

    public int Multiplier { get; set; }

    public int ComponentTime { get; set; }

    public long OrderId { get; set; }

    public virtual ICollection<BagComponent> BagComponents { get; set; } = new List<BagComponent>();

    public virtual Order Order { get; set; } = null!;
}
