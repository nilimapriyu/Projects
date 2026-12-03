using System.Text;
using BE.Common;
using BE.Repositories;

namespace BE.Services.Export;

public class OrdersExportStrategy : IExportStrategy
{
    private readonly IOrderRepository _orderRepository;

    public string EntityType => "orders";

    public OrdersExportStrategy(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<(byte[] FileBytes, string FileName)> GenerateCsvAsync()
    {
        var orders = await _orderRepository.GetAllAsync();

        var sb = new StringBuilder();
        // CSV Header
        sb.AppendLine("OrderID,OrderNumber,CustomerName,CustomerEmail,RestaurantName,DeliveryAddress,Status,TotalAmount,CreatedAt");

        foreach (var o in orders)
        {
            var orderId = o.Id;
            var orderNum = $"#ORD-{o.Id.ToString()[..6].ToUpper()}";
            var custName = CsvBuilder.Escape(o.Customer?.Name ?? "N/A");
            var custEmail = o.Customer?.Email ?? "N/A";
            var restName = CsvBuilder.Escape(o.Restaurant?.Name ?? "N/A");
            var address = CsvBuilder.Escape(o.DeliveryAddress);
            var status = o.Status.ToString();
            var amount = o.TotalAmount.ToString("F2");
            var date = o.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");

            sb.AppendLine($"{orderId},{orderNum},{custName},{custEmail},{restName},{address},{status},{amount},{date}");
        }

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        var fileName = $"Zwigy_Global_Orders_{DateTime.UtcNow:yyyyMMdd}.csv";

        return (bytes, fileName);
    }
}
