using System.ComponentModel.DataAnnotations;

namespace GomixBakery.Application.DTOs.Orders;

public record CreateOrderDto
{
    [Required]
    [MaxLength(50)]
    public required string CustomerName { get; init; }
    
    [Required]
    [Phone]
    public required int Phone { get; init; }
    
    [MinLength(1)]
    public required ICollection<OrderBreadItemDto> Breads { get; init; }

    public int Total => Breads.Sum(bread => bread.Price * bread.Quantity);
}