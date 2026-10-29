using System.Text;
using BE.Common;
using BE.Repositories;

namespace BE.Services.Export;

public class RestaurantsExportStrategy : IExportStrategy
{
    private readonly IRestaurantRepository _restaurantRepository;

    public string EntityType => "restaurants";

    public RestaurantsExportStrategy(IRestaurantRepository restaurantRepository)
    {
        _restaurantRepository = restaurantRepository;
    }

    public async Task<(byte[] FileBytes, string FileName)> GenerateCsvAsync()
    {
        // includePending = true taaki approved aur pending dono restaurants export ho
        var restaurants = await _restaurantRepository.GetAllAsync(includePending: true);

        var sb = new StringBuilder();
        // CSV Header
        sb.AppendLine("RestaurantId,Name,OwnerName,CuisineType,Address,IsApproved,CreatedAt");

        foreach (var r in restaurants)
        {
            var id = r.Id;
            var name = CsvBuilder.Escape(r.Name);
            var ownerName = CsvBuilder.Escape(r.Owner?.Name ?? "N/A");
            var cuisine = CsvBuilder.Escape(r.CuisineType);
            var address = CsvBuilder.Escape(r.Address);
            var isApproved = r.IsApproved ? "Approved" : "Pending";
            var createdAt = r.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");

            sb.AppendLine($"{id},{name},{ownerName},{cuisine},{address},{isApproved},{createdAt}");
        }

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        var fileName = $"Zwigy_Restaurants_{DateTime.UtcNow:yyyyMMdd}.csv";

        return (bytes, fileName);
    }
}
