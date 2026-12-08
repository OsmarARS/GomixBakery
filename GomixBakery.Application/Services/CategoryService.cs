using ErrorOr;
using GomixBakery.Application.Contracts;
using GomixBakery.Application.DTOs.Categories;
using GomixBakery.Application.Errors;
using GomixBakery.Application.Mapping;
using GomixBakery.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace GomixBakery.Application.Services;

public class CategoryService(GomixBakeryDbContext context, CategoryMapper mapper) : ICategoryService
{
    public async Task<ErrorOr<List<ReadCategoryDto>>> GetAllAsync()
    {
        var categories = await context.Categories
            .AsNoTracking()
            .ToListAsync();

        var readDtos = categories
            .Select(category => mapper.ToReadDto(category))
            .ToList();

        return readDtos;
    }

    public async Task<ErrorOr<ReadCategoryDto>> GetByIdAsync(int id)
    {
        var category = await context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(category => category.Id == id);

        if (category is null)
        {
            return CategoryErrors.CategoryNotFound(id);
        }

        var readDto = mapper.ToReadDto(category);

        return readDto;
    }

    public async Task<ErrorOr<ReadCategoryDto>> CreateAsync(CreateCategoryDto createDto)
    {
        var category = mapper.ToEntity(createDto);

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var readDto = mapper.ToReadDto(category);

        return readDto;
    }

    public async Task<ErrorOr<ReadCategoryDto>> UpdateAsync(int id, UpdateCategoryDto updateDto)
    {
        var existingCategory = await context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(category => category.Id == id);

        if (existingCategory is null)
        {
            return CategoryErrors.CategoryNotFound(id);
        }
        
        mapper.UpdateEntity(updateDto, existingCategory);
        await context.SaveChangesAsync();

        var readDto = mapper.ToReadDto(existingCategory);

        return readDto;
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(int id)
    {
        var categoryToBeDeleted = await context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(category => category.Id == id);
        
        if (categoryToBeDeleted is null)
        {
            return CategoryErrors.CategoryNotFound(id);
        }

        context.Categories.Remove(categoryToBeDeleted);
        await context.SaveChangesAsync();

        return Result.Deleted;
    }
}