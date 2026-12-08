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
            .FirstOrDefaultAsync(bread => bread.Id == id);

        if (bread is null)
        {
            return BreadErrors.BreadNotFound(id);
        }

        return mapper.ToReadDto(bread);
    }

    public async Task<ErrorOr<ReadBreadDto>> CreateAsync(CreateBreadDto createDto)
    {
        var bread = mapper.ToEntity(createDto);

        context.Breads.Add(bread);
        await context.SaveChangesAsync();

        var readDto = mapper.ToReadDto(bread);
        return readDto;
    }

    public async Task<ErrorOr<ReadBreadDto>> UpdateAsync(int id, UpdateBreadDto updateDto)
    {
        var existingBread = await context.Breads.FindAsync(id);

        if (existingBread is null)
        {
            return BreadErrors.BreadNotFound(id);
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
}