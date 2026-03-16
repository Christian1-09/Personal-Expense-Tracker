using ExpenseTracker.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.Interface
{
    public interface IExpenseRepository
    {
        Task<IEnumerable<Expense>> GetAllAsync();
        Task<IEnumerable<Expense>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Expense>> GetByUserIdAndCategoryAsync(int userId, int categoryId);
        Task<IEnumerable<Expense>> GetByDateRangeAsync(int userId, DateTime from, DateTime to);
        Task<Expense?> GetByIdAsync(int id);
        Task<Expense?> GetByIdAndUserIdAsync(int id, int userId);
        Task<Expense> CreateAsync(Expense expense);
        Task<Expense?> UpdateAsync(int id, Expense expense);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<decimal> GetTotalByUserIdAsync(int userId);
        Task<decimal> GetTotalByUserIdAndCategoryAsync(int userId, int categoryId);
        Task<decimal> GetTotalByDateRangeAsync(int userId, DateTime from, DateTime to);
    }
}
