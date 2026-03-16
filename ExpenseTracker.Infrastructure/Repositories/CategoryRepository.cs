using ExpenseTracker.Application.Interface;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
            => await _context.Categories
                .Include(c => c.User)
                .Include(c => c.Expenses)
                .ToListAsync();

        public async Task<IEnumerable<Category>> GetByUserIdAsync(int userId)
            => await _context.Categories
                .Where(c => c.UserId == userId)
                .Include(c => c.Expenses)
                .ToListAsync();

        public async Task<Category?> GetByIdAsync(int id)
            => await _context.Categories
                .Include(c => c.User)
                .Include(c => c.Expenses)
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<Category?> GetByIdAndUserIdAsync(int id, int userId)
            => await _context.Categories
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        public async Task<Category> CreateAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<Category?> UpdateAsync(int id, Category updated)
        {
            var existing = await _context.Categories.FindAsync(id);
            if (existing is null) return null;

            existing.Name = updated.Name;
            existing.Description = updated.Description;
            existing.Color = updated.Color;
            existing.Icon = updated.Icon;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category is null) return false;

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.Categories.AnyAsync(c => c.Id == id);

        public async Task<bool> NameExistsForUserAsync(string name, int userId)
            => await _context.Categories.AnyAsync(c =>
                c.Name.ToLower() == name.ToLower() && c.UserId == userId);
    }
}
