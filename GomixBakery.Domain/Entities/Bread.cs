using GomixBakery.Domain.Entities.Common;

namespace GomixBakery.Domain.Entities;

public class Bread : BaseEntity
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Recipe { get; set; }

    public Category? Category { get; set; }
    public required int CategoryId { get; set; }
}