using GomixBakery.Domain.Entities.Common;

namespace GomixBakery.Domain.Entities;

public class Order : BaseEntity
{
    public required string CustomerName { get; set; }
    public int Phone { get; set; }
    public int Total { get; set; }
    public ICollection<Bread> Breads { get; set; } = [];
}