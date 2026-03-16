using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ExpenseTracker.Application.DTOs
{
    public record ExpenseCreateDto(

    [Required, MinLength(2)] string Title,
    [Required, Range(0.01, double.MaxValue)] decimal Amount,
    [Required] DateTime ExpenseDate,
    string? Notes,
    [Required] int UserId,
    [Required] int CategoryId
);

    public record ExpenseUpdateDto(
        [Required, MinLength(2)] string Title,
        [Required, Range(0.01, double.MaxValue)] decimal Amount,
        [Required] DateTime ExpenseDate,
        string? Notes,
        [Required] int CategoryId
    );

    public record ExpenseResponseDto(
        int Id,
        string Title,
        decimal Amount,
        DateTime ExpenseDate,
        string? Notes,
        DateTime CreatedAt,
        int UserId,
        string OwnerUsername,
        int CategoryId,
        string CategoryName,
        string CategoryColor
    );

    public record ExpenseSummaryDto(
        int UserId,
        string Username,
        decimal TotalAmount,
        int ExpenseCount

            );
    
}
