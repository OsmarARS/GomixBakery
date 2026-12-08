using System.ComponentModel.DataAnnotations;

namespace GomixBakery.Application.DTOs.Categories;

public record UpdateCategoryDto
{
    [Required]
    [MaxLength(50)]
    public required string Name { get; init; }
}