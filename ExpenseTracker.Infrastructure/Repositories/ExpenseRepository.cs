using ExpenseTracker.Application.Interface;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Infrastructure.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly AppDbContext _context;

        public ExpenseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Expense>> GetAllAsync()
            => await _context.Expenses
                .Include(e => e.User)
                .Include(e => e.Category)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();

        public async Task<IEnumerable<Expense>> GetByUserIdAsync(int userId)
            => await _context.Expenses
                .Where(e => e.UserId == userId)
                .Include(e => e.Category)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();

        public async Task<IEnumerable<Expense>> GetByUserIdAndCategoryAsync(int userId, int categoryId)
            => await _context.Expenses
                .Where(e => e.UserId == userId && e.CategoryId == categoryId)
                .Include(e => e.Category)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();

        public async Task<IEnumerable<Expense>> GetByDateRangeAsync(int userId, DateTime from, DateTime to)
            => await _context.Expenses
                .Where(e => e.UserId == userId && e.ExpenseDate >= from && e.ExpenseDate <= to)
                .Include(e => e.Category)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();

        public async Task<Expense?> GetByIdAsync(int id)
            => await _context.Expenses
                .Include(e => e.User)
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == id);

        public async Task<Expense?> GetByIdAndUserIdAsync(int id, int userId)
            => await _context.Expenses
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

        public async Task<Expense> CreateAsync(Expense expense)
        {
            expense.CreatedAt = DateTime.UtcNow;
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
            return expense;
        }

        public async Task<Expense?> UpdateAsync(int id, Expense updated)
        {
            var existing = await _context.Expenses.FindAsync(id);
            if (existing is null) return null;

            existing.Title = updated.Title;
            existing.Amount = updated.Amount;
            existing.ExpenseDate = updated.ExpenseDate;
            existing.Notes = updated.Notes;
            existing.CategoryId = updated.CategoryId;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense is null) return false;

            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.Expenses.AnyAsync(e => e.Id == id);

        public async Task<decimal> GetTotalByUserIdAsync(int userId)
            => await _context.Expenses
                .Where(e => e.UserId == userId)
                .SumAsync(e => e.Amount);

        public async Task<decimal> GetTotalByUserIdAndCategoryAsync(int userId, int categoryId)
            => await _context.Expenses
                .Where(e => e.UserId == userId && e.CategoryId == categoryId)
                .SumAsync(e => e.Amount);

        public async Task<decimal> GetTotalByDateRangeAsync(int userId, DateTime from, DateTime to)
            => await _context.Expenses
                .Where(e => e.UserId == userId && e.ExpenseDate >= from && e.ExpenseDate <= to)
                .SumAsync(e => e.Amount);
    }
}
