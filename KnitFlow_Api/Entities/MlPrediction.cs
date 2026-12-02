using System;
using System.Collections.Generic;

namespace KnitFlow_Api.Entities;

public partial class MlPrediction
{
    public long PredictionId { get; set; }

    public long OrderId { get; set; }

    public int EstimatedBagMinutes { get; set; }

    public int DelayRiskDays { get; set; }

    public decimal RemainingWorkHours { get; set; }

    public DateTime PredictedAt { get; set; }

    public virtual Order Order { get; set; } = null!;
}
