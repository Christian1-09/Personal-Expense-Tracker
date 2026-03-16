using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ExpenseTracker.Application.DTOs
{
    public record UserCreateDto(

    [Required, MinLength(2)] string FullName,
    [Required, MinLength(3)] string Username,
    [Required, EmailAddress] string Email
);

    public record UserUpdateDto(
        [Required, MinLength(2)] string FullName,
        [Required, MinLength(3)] string Username,
        [Required, EmailAddress] string Email
    );

    public record UserResponseDto(
        int Id,
        string FullName,
        string Username,
        string Email,
        DateTime CreatedAt,
        int TotalExpenses,
        int TotalCategories


 );
    
}
