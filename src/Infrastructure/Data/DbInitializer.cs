using System;
using System.Linq;
using Domain.Entities;
using Application.Interfaces;

namespace Infrastructure.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context, IPasswordHasher passwordHasher)
        {
            context.Database.EnsureCreated();

            // Seed Users
            if (!context.Users.Any())
            {
                var admin = new User
                {
                    Username = "admin",
                    PasswordHash = passwordHasher.HashPassword("AdminPass123!"),
                    Role = "Admin"
                };

                var user = new User
                {
                    Username = "user",
                    PasswordHash = passwordHasher.HashPassword("UserPass123!"),
                    Role = "User"
                };

                context.Users.AddRange(admin, user);
                context.SaveChanges();
            }

            // Seed Products and Items
            if (!context.Products.Any())
            {
                var laptop = new Product
                {
                    ProductName = "Laptop",
                    CreatedBy = "System",
                    CreatedOn = DateTime.UtcNow
                };

                var smartphone = new Product
                {
                    ProductName = "Smartphone",
                    CreatedBy = "System",
                    CreatedOn = DateTime.UtcNow
                };

                context.Products.AddRange(laptop, smartphone);
                context.SaveChanges();

                var laptopItems = new[]
                {
                    new Item { ProductId = laptop.Id, Quantity = 10 },
                    new Item { ProductId = laptop.Id, Quantity = 5 }
                };

                var phoneItems = new[]
                {
                    new Item { ProductId = smartphone.Id, Quantity = 25 }
                };

                context.Items.AddRange(laptopItems);
                context.Items.AddRange(phoneItems);
                context.SaveChanges();
            }
        }
    }
}
