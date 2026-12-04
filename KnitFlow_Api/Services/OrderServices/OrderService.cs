using KnitFlow_Api.Context;
using KnitFlow_Api.Entities;
using KnitFlow_Api.Services.LogServices;
using Microsoft.EntityFrameworkCore;

namespace KnitFlow_Api.Services.OrderServices
{
    public class OrderService : IOrderService
    {
        private readonly KnitFlowContext _context;
        private readonly ILogsServices _logsServices;

        public OrderService(KnitFlowContext context, ILogsServices logsServices)
        {
            _context = context;
            _logsServices = logsServices;
        }

        public async Task<(bool Success, string Message, long? OrderNo)> CreateOrderAsync(Dtos.OrderDto.CreateOrderDto dto, long CreatedByUserId)
        {
            if(dto.BagCapacity <= 0)
            {
                return (false, "Çuval kapasitesi 0'dan büyük olmalıdır.", null);
            }

            if(dto.Components.Count == 0)
            {
                return (false, "En az 1 bileşen (parça) eklemelisiniz.", null);
            }

            if(dto.Distributions.Count == 0)
            {
                return (false, "En az 1 renk/beden dağılımı eklemelisiniz.", null);
            }

            var UserExists = await _context.Users.AnyAsync(x => x.UserId == CreatedByUserId);

            if(!UserExists)
            {
                return (false, "Siparişi oluşturan kullanıcı bulunamadı.", null);
            }

            var order = new Order
            {
                CustomerName = dto.CustomerName,
                OrderName = dto.OrderName,
                DeliveryDate = dto.DeliveryDate,
                BagCapacity = dto.BagCapacity,
                Status = "Bekliyor",
                CreatedBy = CreatedByUserId,
                CreatedAt = DateTime.UtcNow
            };

            var components = new List<ProductComponent>();

            foreach (var c in dto.Components)
            {
                var component = new ProductComponent
                {
                    ComponentName = c.ComponentName,
                    Multiplier = c.Multiplier,
                    ComponentTime = c.ComponentTime
                };
                order.ProductComponents.Add(component);
                components.Add(component);
            }


            int totalBags = 0;
            int totalKomple = 0;

            foreach ( var d in dto.Distributions)
            {
                totalKomple += d.PlannedQty;

                var dist = new Distribution
                {
                    Color = d.Color,
                    BatchNo = d.BatchNo,
                    Size = d.Size,
                    PlannedQty = d.PlannedQty
                };

                int remaining = d.PlannedQty;
                int bagNo = 1;


                while(remaining > 0)
                {
                    int BagQty = Math.Min(dto.BagCapacity, remaining);

                    var bag = new Bag
                    {
                        BagNo = bagNo,
                        PlannedQty = BagQty,
                        Status = "Bekliyor",
                    };

                    foreach (var comp in components)
                    {
                        bag.BagComponents.Add(new BagComponent
                        {
                            ProductComponent = comp,
                            PlannedQty = BagQty * comp.Multiplier,
                            Status = "Bekliyor"
                        });
                    }

                    dist.Bags.Add(bag);

                    remaining -= BagQty;
                    bagNo++;
                    totalBags++;
                }
                order.Distributions.Add(dist);
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            await _logsServices.AddLogAsync(
        "Success",
        $"Yeni sipariş oluşturdu: ORD-{order.OrderNo} - {order.CustomerName} ({totalKomple} Komple, {totalBags} Çuval, {components.Count} Bileşen)",
        CreatedByUserId,
        order.OrderNo );

            return (true, $"ORD-{order.OrderNo} sipariş ve {totalBags} çuval başarıyla oluşturuldu.", order.OrderNo);
        }

    }
}
