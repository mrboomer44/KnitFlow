namespace KnitFlow_Api.Dtos.OrderDto
{
    public class CreateOrderDto
    {
        public string CustomerName { get; set; } = null!;
        public string OrderName { get; set; } = null!;
        public DateOnly DeliveryDate { get; set; }
        public int BagCapacity { get; set; }
        public long CreatedBy { get; set; }

        public List<CreateOrderCComponentDto> Components { get; set; } = new();
        public List<CreateOrderDistributionDto> Distributions { get; set; } = new();
    }

    public class CreateOrderCComponentDto
    {
        public string ComponentName { get; set; } = null!;
        public int Multiplier { get; set; }
        public int ComponentTime { get; set; }
    }

    public class CreateOrderDistributionDto
    {
        public string Color { get; set; } = null!;
        public int BatchNo { get; set; }
        public string Size { get; set; } = null!;
        public int PlannedQty { get; set; }
    }
    
}
