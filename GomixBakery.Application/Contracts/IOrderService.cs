using ErrorOr;
using GomixBakery.Application.DTOs.Orders;

namespace GomixBakery.Application.Contracts;

public interface IOrderService
{
    Task<ErrorOr<List<ReadOrderDto>>> GetAllAsync();
    Task<ErrorOr<ReadOrderDto>> GetByIdAsync(int id);
    Task<ErrorOr<ReadOrderDto>> CreateAsync(CreateOrderDto createDto);
    Task<ErrorOr<ReadOrderDto>> UpdateAsync(int id, UpdateOrderDto updateDto);
    Task<ErrorOr<Updated>> ModifyStatusAsync(int id);
}