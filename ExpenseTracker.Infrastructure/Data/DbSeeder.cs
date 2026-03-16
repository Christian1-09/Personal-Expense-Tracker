using ExpenseTracker.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Infrastructure.Data
{
   public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Users.Any()) return; // already seeded

            // ── Users ──────────────────────────────────────────────
            var user1 = new User
            {
                FullName = "Juan dela Cruz",
                Username = "juandc",
                Email = "juan@example.com",
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            };
            var user2 = new User
            {
                FullName = "Maria Santos",
                Username = "mariasantos",
                Email = "maria@example.com",
                CreatedAt = DateTime.UtcNow.AddDays(-20)
            };

            context.Users.AddRange(user1, user2);
            context.SaveChanges();

            // ── Categories ────────────────────────────────────────
            var catFood = new Category
            {
                Name = "Food & Dining",
                Description = "Restaurants, groceries, delivery",
                Color = "#EF4444",
                Icon = "utensils",
                UserId = user1.Id
            };
            var catTransport = new Category
            {
                Name = "Transportation",
                Description = "Fuel, Grab, commute",
                Color = "#3B82F6",
                Icon = "car",
                UserId = user1.Id
            };
            var catEntertainment = new Category
            {
                Name = "Entertainment",
                Description = "Movies, streaming, events",
                Color = "#8B5CF6",
                Icon = "film",
                UserId = user1.Id
            };
            var catUtilities = new Category
            {
                Name = "Utilities",
                Description = "Electricity, water, internet, phone",
                Color = "#10B981",
                Icon = "bolt",
                UserId = user2.Id
            };
            var catHealth = new Category
            {
                Name = "Healthcare",
                Description = "Medicine, check-ups, insurance",
                Color = "#F59E0B",
                Icon = "heart",
                UserId = user2.Id
            };

            context.Categories.AddRange(catFood, catTransport, catEntertainment, catUtilities, catHealth);
            context.SaveChanges();

            // ── Expenses ──────────────────────────────────────────
            context.Expenses.AddRange(
                new Expense { Title = "SM Grocery Run", Amount = 1_850.00m, ExpenseDate = DateTime.UtcNow.AddDays(-10), Notes = "Weekly groceries", UserId = user1.Id, CategoryId = catFood.Id },
                new Expense { Title = "Jollibee Family Meal", Amount = 650.00m, ExpenseDate = DateTime.UtcNow.AddDays(-9), Notes = null, UserId = user1.Id, CategoryId = catFood.Id },
                new Expense { Title = "Grab to BGC", Amount = 180.00m, ExpenseDate = DateTime.UtcNow.AddDays(-8), Notes = "Meeting", UserId = user1.Id, CategoryId = catTransport.Id },
                new Expense { Title = "Petron Full Tank", Amount = 1_200.00m, ExpenseDate = DateTime.UtcNow.AddDays(-7), Notes = "Gas top-up", UserId = user1.Id, CategoryId = catTransport.Id },
                new Expense { Title = "Netflix Subscription", Amount = 549.00m, ExpenseDate = DateTime.UtcNow.AddDays(-6), Notes = "Monthly plan", UserId = user1.Id, CategoryId = catEntertainment.Id },
                new Expense { Title = "Cinema Tickets x2", Amount = 420.00m, ExpenseDate = DateTime.UtcNow.AddDays(-4), Notes = "Date night", UserId = user1.Id, CategoryId = catEntertainment.Id },
                new Expense { Title = "Meralco Bill", Amount = 3_400.00m, ExpenseDate = DateTime.UtcNow.AddDays(-5), Notes = "February electric bill", UserId = user2.Id, CategoryId = catUtilities.Id },
                new Expense { Title = "PLDT Fiber", Amount = 1_699.00m, ExpenseDate = DateTime.UtcNow.AddDays(-5), Notes = "Monthly internet", UserId = user2.Id, CategoryId = catUtilities.Id },
                new Expense { Title = "Mercury Drug", Amount = 520.00m, ExpenseDate = DateTime.UtcNow.AddDays(-3), Notes = "Vitamins and paracetamol", UserId = user2.Id, CategoryId = catHealth.Id },
                new Expense { Title = "Annual Physical Exam", Amount = 2_800.00m, ExpenseDate = DateTime.UtcNow.AddDays(-2), Notes = "Company clinic", UserId = user2.Id, CategoryId = catHealth.Id }
            );
            context.SaveChanges();
        }

    }
}
