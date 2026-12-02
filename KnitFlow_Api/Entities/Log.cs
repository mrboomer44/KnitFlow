using System;
using System.Collections.Generic;

namespace KnitFlow_Api.Entities;

public partial class Log
{
    public long LogId { get; set; }

    public long? UserId { get; set; }

    public string LogType { get; set; } = null!;

    public string Message { get; set; } = null!;

    public long? OrderId { get; set; }

    public long? BagId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Bag? Bag { get; set; }

    public virtual Order? Order { get; set; }

    public virtual User? User { get; set; }
}
