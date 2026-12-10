using GomixBakery.Domain.Entities.Common;

namespace GomixBakery.Domain.Entities;

public class Order : BaseEntity
{
    public required string CustomerName { get; set; }
    public int Phone { get; set; }
    public int Total { get; set; }
    public Status? Status { get; set; }
    public int StatusId { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}