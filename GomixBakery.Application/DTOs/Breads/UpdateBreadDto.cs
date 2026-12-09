using System.ComponentModel.DataAnnotations;

namespace GomixBakery.Application.DTOs.Breads;

public record UpdateBreadDto
{
    [Required]
    [MaxLength(30)]
    public required string Name { get; init; }
    
    [Required]
    [MaxLength(200)]
    public required string Description { get; init; }
    
    [Required]
    [MaxLength(200)]
    public required string Recipe { get; init; }

    [Required]
    [Range(1, int.MaxValue)]
    public required int CategoryId { get; init; }
}