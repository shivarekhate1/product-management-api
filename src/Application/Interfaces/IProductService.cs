using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.DTOs.Common;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto> GetProductByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PagedResponse<ProductDto>> GetProductsPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<ProductDto> CreateProductAsync(CreateProductDto dto, CancellationToken cancellationToken = default);
        Task UpdateProductAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default);
        Task DeleteProductAsync(int id, CancellationToken cancellationToken = default);
    }
}
