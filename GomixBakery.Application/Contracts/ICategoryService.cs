using ErrorOr;
using GomixBakery.Application.DTOs.Categories;

namespace GomixBakery.Application.Contracts;

public interface ICategoryService
{
    Task<ErrorOr<List<ReadCategoryDto>>> GetAllAsync();
    Task<ErrorOr<ReadCategoryDto>> GetByIdAsync(int id);
    Task<ErrorOr<ReadCategoryDto>> CreateAsync(CreateCategoryDto createDto);
    Task<ErrorOr<ReadCategoryDto>> UpdateAsync(int id, UpdateCategoryDto updateDto);
    Task<ErrorOr<Deleted>> DeleteAsync(int id);
}