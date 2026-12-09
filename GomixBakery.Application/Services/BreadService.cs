using ErrorOr;
using GomixBakery.Application.Contracts;
using GomixBakery.Application.DTOs.Breads;
using GomixBakery.Application.Errors;
using GomixBakery.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using BreadMapper = GomixBakery.Application.Mapping.BreadMapper;

namespace GomixBakery.Application.Services;

public class BreadService(GomixBakeryDbContext context, BreadMapper mapper) : IBreadService
{
    public async Task<ErrorOr<List<ReadBreadDto>>> GetAllAsync()
    {
        var breads = await context.Breads
            .AsNoTracking()
            .Include(bread => bread.Category)
            .ToListAsync();

        var readDtos = breads.Select(bread =>
                mapper.ToReadDto(bread))
            .ToList();

        return readDtos;
    }

    public async Task<ErrorOr<ReadBreadDto>> GetByIdAsync(int id)
    {
        var bread = await context.Breads
            .AsNoTracking()
            .Include(bread => bread.Category)
            .FirstOrDefaultAsync(bread => bread.Id == id);

        if (bread is null)
        {
            return BreadErrors.BreadNotFound(id);
        }

        return mapper.ToReadDto(bread);
    }

    public async Task<ErrorOr<ReadBreadDto>> CreateAsync(CreateBreadDto createDto)
    {
        var category = await context.Categories
            .FirstOrDefaultAsync(category => category.Id == createDto.CategoryId);

        if (category is null)
        {
            return BreadErrors.CategoryNotFound(createDto.CategoryId);
        }
        
        var bread = mapper.ToEntity(createDto);

        context.Breads.Add(bread);
        await context.SaveChangesAsync();

        var readDto = mapper.ToReadDto(bread);
        return readDto;
    }

    public async Task<ErrorOr<ReadBreadDto>> UpdateAsync(int id, UpdateBreadDto updateDto)
    {
        var existingBread = await context.Breads
            .Include(bread => bread.Category)
            .FirstOrDefaultAsync(bread => bread.Id == id);

        if (existingBread is null)
        {
            return BreadErrors.BreadNotFound(id);
        }
        
        var category = await context.Categories
            .FirstOrDefaultAsync(category => category.Id == updateDto.CategoryId);
        
        if (category is null)
        {
            return BreadErrors.CategoryNotFound(updateDto.CategoryId);
        }
        
        mapper.UpdateEntity(updateDto, existingBread);
        await context.SaveChangesAsync();

        var readDto = mapper.ToReadDto(existingBread);
        return readDto;
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(int id)
    {
        var breadToBeDeleted = await context.Breads.FindAsync(id);

        if (breadToBeDeleted is null)
        {
            return BreadErrors.BreadNotFound(id);
        }

        context.Breads.Remove(breadToBeDeleted);
        await context.SaveChangesAsync();

        return Result.Deleted;
    }

    public async Task<ErrorOr<Updated>> ModifyStatusAsync(int id)
    {
        var breadToBeModifiedExist = await context.Breads
            .AsNoTracking()
            .AnyAsync(bread => bread.Id == id);
        
        if (!breadToBeModifiedExist)
        {
            BreadErrors.BreadNotFound(id);
        }

        var rowModified = await context.Database
            .ExecuteSqlInterpolatedAsync($"EXEC dbo.ChangeBreadStatus {id}") > 0;

        if (!rowModified)
        {
            return BreadErrors.BreadStatusNotModified(id);
        }

        return Result.Updated;
    }
}