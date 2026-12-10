namespace GomixBakery.Application.DTOs.Orders;

public record OrderBreadItemDto
{
    public required int Id { get; init; }
    public required int Quantity { get; init; }
    public required int Price { get; init; }
}