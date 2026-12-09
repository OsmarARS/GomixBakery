using ErrorOr;
using GomixBakery.Application.DTOs.Breads;

namespace GomixBakery.Application.Contracts;

public interface IBreadService
{
    Task<ErrorOr<List<ReadBreadDto>>> GetAllAsync();
    Task<ErrorOr<ReadBreadDto>> GetByIdAsync(int id);
    Task<ErrorOr<ReadBreadDto>> CreateAsync(CreateBreadDto createDto);
    Task<ErrorOr<ReadBreadDto>> UpdateAsync(int id, UpdateBreadDto updateDto);
    Task<ErrorOr<Deleted>> DeleteAsync(int id);
    Task<ErrorOr<Updated>> ModifyStatusAsync(int id);
}