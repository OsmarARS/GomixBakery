namespace GomixBakery.Application.DTOs.Orders;

public record OrderBreadDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required int Quantity { get; init; }
    public required int Price { get; init; }
}