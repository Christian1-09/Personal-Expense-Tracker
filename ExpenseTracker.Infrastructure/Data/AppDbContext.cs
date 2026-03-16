using ExpenseTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace ExpenseTracker.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Expense> Expenses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User
            modelBuilder.Entity<User>(e =>
            {
                e.HasKey(u => u.Id);
                e.HasIndex(u => u.Username).IsUnique();
                e.HasIndex(u => u.Email).IsUnique();
                e.Property(u => u.FullName).IsRequired().HasMaxLength(100);
                e.Property(u => u.Username).IsRequired().HasMaxLength(50);
                e.Property(u => u.Email).IsRequired().HasMaxLength(150);
            });

            // Category
            modelBuilder.Entity<Category>(e =>
            {
                e.HasKey(c => c.Id);
                e.Property(c => c.Name).IsRequired().HasMaxLength(80);
                e.Property(c => c.Color).HasMaxLength(20);
                e.Property(c => c.Icon).HasMaxLength(50);

                e.HasOne(c => c.User)
                 .WithMany(u => u.Categories)
                 .HasForeignKey(c => c.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // Expense
            modelBuilder.Entity<Expense>(e =>
            {
                e.HasKey(ex => ex.Id);
                e.Property(ex => ex.Title).IsRequired().HasMaxLength(150);
                e.Property(ex => ex.Amount).HasPrecision(18, 2);

                e.HasOne(ex => ex.User)
                 .WithMany(u => u.Expenses)
                 .HasForeignKey(ex => ex.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(ex => ex.Category)
                 .WithMany(c => c.Expenses)
                 .HasForeignKey(ex => ex.CategoryId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }

    }
}
