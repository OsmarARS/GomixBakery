using GomixBakery.Application.DTOs.Breads;
using GomixBakery.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace GomixBakery.Application.Mapping;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class BreadMapper
{
    public partial ReadBreadDto ToReadDto(Bread source);

    [MapperIgnoreTarget(nameof(Bread.Id))]
    [MapperIgnoreTarget(nameof(Bread.IsAvailable))]
    [MapperIgnoreTarget(nameof(Bread.Category))]
    [MapperIgnoreTarget(nameof(Bread.DateCreated))]
    [MapperIgnoreTarget(nameof(Bread.DateModified))]
    public partial Bread ToEntity(CreateBreadDto source);

    [MapperIgnoreTarget(nameof(Bread.Id))]
    [MapperIgnoreTarget(nameof(Bread.IsAvailable))]
    [MapperIgnoreTarget(nameof(Bread.Category))]
    [MapperIgnoreTarget(nameof(Bread.DateCreated))]
    [MapperIgnoreTarget(nameof(Bread.DateModified))]
    public partial void UpdateEntity(UpdateBreadDto source, Bread target);
}