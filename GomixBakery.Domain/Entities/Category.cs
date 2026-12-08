using GomixBakery.Domain.Entities.Common;

namespace GomixBakery.Domain.Entities;

public class Category : BaseEntity
{
    public required string Name { get; set; }

    public ICollection<Bread> Breads { get; set; } = [];
}