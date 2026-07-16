using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IItemService
    {
        Task<ItemDto> GetItemByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ItemDto>> GetItemsByProductIdAsync(int productId, CancellationToken cancellationToken = default);
        Task<ItemDto> CreateItemAsync(CreateItemDto dto, CancellationToken cancellationToken = default);
        Task UpdateItemAsync(int id, UpdateItemDto dto, CancellationToken cancellationToken = default);
        Task DeleteItemAsync(int id, CancellationToken cancellationToken = default);
    }
}
