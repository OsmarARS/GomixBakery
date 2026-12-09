namespace GomixBakery.Application.DTOs.Breads;

public record ReadBreadDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required int CategoryId { get; init; }
    public required string CategoryName { get; init; }
    public required bool IsAvailable { get; init; }
}