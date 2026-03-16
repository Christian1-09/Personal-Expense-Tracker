using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ExpenseTracker.Application.DTOs
{
    public record CategoryCreateDto(

    [Required, MinLength(2)] string Name,
    string? Description,
    string Color,
    string Icon,
    [Required] int UserId
);

    public record CategoryUpdateDto(
        [Required, MinLength(2)] string Name,
        string? Description,
        string Color,
        string Icon
    );

    public record CategoryResponseDto(
        int Id,
        string Name,
        string? Description,
        string Color,
        string Icon,
        int UserId,
        string OwnerUsername,
        int ExpenseCount


            );
    
}
