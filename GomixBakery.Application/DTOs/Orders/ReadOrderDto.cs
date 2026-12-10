namespace GomixBakery.Application.DTOs.Orders;

public record ReadOrderDto
{
    public required int Id { get; init; }
    public required string CustomerName { get; init; }
    public required int Phone { get; init; }
    public required int Total { get; init; }
    public required string StatusDescription { get; init; }
    public ICollection<OrderBreadDto> Breads { get; init; } = [];
}