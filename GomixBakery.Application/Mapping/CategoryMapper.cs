using GomixBakery.Application.DTOs.Categories;
using GomixBakery.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace GomixBakery.Application.Mapping;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class CategoryMapper
{
    public partial ReadCategoryDto ToReadDto(Category source);

    [MapperIgnoreTarget(nameof(Category.Id))]
    [MapperIgnoreTarget(nameof(Category.IsAvailable))]
    [MapperIgnoreTarget(nameof(Category.DateCreated))]
    [MapperIgnoreTarget(nameof(Category.DateModified))]
    [MapperIgnoreTarget(nameof(Category.Breads))]
    public partial Category ToEntity(CreateCategoryDto source);

    [MapperIgnoreTarget(nameof(Category.Id))]
    [MapperIgnoreTarget(nameof(Category.IsAvailable))]
    [MapperIgnoreTarget(nameof(Category.DateCreated))]
    [MapperIgnoreTarget(nameof(Category.DateModified))]
    [MapperIgnoreTarget(nameof(Category.Breads))]
    public partial void UpdateEntity(UpdateCategoryDto source, Category target);
}