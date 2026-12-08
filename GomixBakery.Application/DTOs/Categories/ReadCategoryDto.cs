namespace GomixBakery.Application.DTOs.Categories;

public record ReadCategoryDto
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public bool IsAvailable { get; init; }
}