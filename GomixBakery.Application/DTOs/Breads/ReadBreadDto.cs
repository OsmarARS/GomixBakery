namespace GomixBakery.Application.DTOs.Breads;

public record ReadBreadDto
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public bool IsAvailable { get; init; }
}