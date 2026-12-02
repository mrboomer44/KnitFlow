using System;
using System.Collections.Generic;

namespace KnitFlow_Api.Entities;

public partial class Order
{
    public long OrderNo { get; set; }

    public string CustomerName { get; set; } = null!;

    public string OrderName { get; set; } = null!;

    public DateOnly DeliveryDate { get; set; }

    public int BagCapacity { get; set; }

    public string Status { get; set; } = null!;

    public long CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<Distribution> Distributions { get; set; } = new List<Distribution>();

    public virtual ICollection<Log> Logs { get; set; } = new List<Log>();

    public virtual ICollection<MlPrediction> MlPredictions { get; set; } = new List<MlPrediction>();

    public virtual ICollection<ProductComponent> ProductComponents { get; set; } = new List<ProductComponent>();
}
