using BE.Common;
using BE.Entities;

namespace BE.Database;

public static class DbSeeder
{
    public static async Task SeedAsync(ZwigyDbContext context)
    {
        if (!context.Users.Any())
        {
            var admin = new UserEntity
            {
                Id = Guid.NewGuid(),
                Name = "Zwigy Admin",
                Email = "admin@zwigy.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("ZwigyAdmin99!"),
                Role = UserRole.Admin,
                CreatedAt = DateTime.UtcNow
            };

            var owner = new UserEntity
            {
                Id = Guid.NewGuid(),
                Name = "Jean Dupont",
                Email = "owner@bistro.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("BistroOwner99!"),
                Role = UserRole.Hotel,
                CreatedAt = DateTime.UtcNow
            };

            var customer = new UserEntity
            {
                Id = Guid.NewGuid(),
                Name = "Jane Doe",
                Email = "customer@gmail.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer99!"),
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow
            };

            var rider = new UserEntity
            {
                Id = Guid.NewGuid(),
                Name = "John Speed",
                Email = "rider@delivery.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Rider99!"),
                Role = UserRole.DeliveryPartner,
                CreatedAt = DateTime.UtcNow
            };

            context.Users.AddRange(admin, owner, customer, rider);
            await context.SaveChangesAsync();

            var restaurant = new RestaurantEntity
            {
                Id = Guid.NewGuid(),
                OwnerId = owner.Id,
                Name = "Le Bistro Rouge",
                Address = "45 Wine Cellar Ave, Cabernet District",
                CuisineType = "French & Fine Dining",
                IsApproved = true
            };
            context.Restaurants.Add(restaurant);
            await context.SaveChangesAsync();

            var dish1 = new MenuItemEntity
            {
                Id = Guid.NewGuid(),
                RestaurantId = restaurant.Id,
                Name = "Boeuf Bourguignon",
                Description = "Slow-cooked beef braised in rich red Burgundy wine, beef broth, carrots, garlic, and onions.",
                Price = 850.00m,
                IsAvailable = true
            };
            var dish2 = new MenuItemEntity
            {
                Id = Guid.NewGuid(),
                RestaurantId = restaurant.Id,
                Name = "Coq au Vin",
                Description = "Chicken quarters braised with red wine, lardons, mushrooms, and a touch of brandy.",
                Price = 690.00m,
                IsAvailable = true
            };
            var dish3 = new MenuItemEntity
            {
                Id = Guid.NewGuid(),
                RestaurantId = restaurant.Id,
                Name = "Canard à l'Orange",
                Description = "Roasted duck breast with a sweet and sour orange sauce, served with roasted root vegetables.",
                Price = 980.00m,
                IsAvailable = true
            };
            var dish4 = new MenuItemEntity
            {
                Id = Guid.NewGuid(),
                RestaurantId = restaurant.Id,
                Name = "Châteauneuf-du-Pape Glass",
                Description = "Premium bold red wine glass featuring deep red fruit aromas and spices.",
                Price = 450.00m,
                IsAvailable = true
            };
            context.MenuItems.AddRange(dish1, dish2, dish3, dish4);
            await context.SaveChangesAsync();

            var riderProfile = new DeliveryProfileEntity
            {
                Id = Guid.NewGuid(),
                DeliveryPartnerId = rider.Id,
                VehicleNumber = "WINE-RIDER-99",
                IsAvailable = true
            };
            context.DeliveryProfiles.Add(riderProfile);
            await context.SaveChangesAsync();
        }
    }
}
