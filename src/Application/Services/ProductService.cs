using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Application.DTOs;
using Application.DTOs.Common;
using Application.Interfaces;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public ProductService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _currentUserService = currentUserService;
            _dateTimeProvider = dateTimeProvider;
        }

        public Task<ProductDto> GetProductByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = _unitOfWork.Repository<Product>()
                .GetQueryable()
                .Where(p => p.Id == id)
                .Select(p => new Product
                {
                    Id = p.Id,
                    ProductName = p.ProductName,
                    CreatedBy = p.CreatedBy,
                    CreatedOn = p.CreatedOn,
                    ModifiedBy = p.ModifiedBy,
                    ModifiedOn = p.ModifiedOn,
                    Items = p.Items
                })
                .FirstOrDefault();

            if (product == null)
            {
                throw new NotFoundException(nameof(Product), id);
            }

            return Task.FromResult(_mapper.Map<ProductDto>(product));
        }

        public async Task<PagedResponse<ProductDto>> GetProductsPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var repo = _unitOfWork.Repository<Product>();
            
            var totalRecords = await repo.CountAsync(cancellationToken: cancellationToken);
            
            var pagedProducts = await repo.GetPagedAsync(
                pageNumber: pageNumber,
                pageSize: pageSize,
                includeProperties: "Items",
                cancellationToken: cancellationToken
            );

            var mappedData = _mapper.Map<IReadOnlyList<ProductDto>>(pagedProducts);
            return new PagedResponse<ProductDto>(mappedData, pageNumber, pageSize, totalRecords);
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
        {
            var product = _mapper.Map<Product>(dto);
            
            var currentUser = _currentUserService.Username ?? "System";
            var now = _dateTimeProvider.UtcNow;

            product.CreatedBy = currentUser;
            product.CreatedOn = now;

            // Nested items also get mapped via AutoMapper. Let's make sure we configure their foreign keys or let EF handle it.
            // Since we're inserting product, EF will automatically link them and insert them in the same transaction.

            var createdProduct = await _unitOfWork.Repository<Product>().AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<ProductDto>(createdProduct);
        }

        public async Task UpdateProductAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default)
        {
            var repo = _unitOfWork.Repository<Product>();
            var product = await repo.GetByIdAsync(id, cancellationToken);

            if (product == null)
            {
                throw new NotFoundException(nameof(Product), id);
            }

            product.ProductName = dto.ProductName;
            product.ModifiedBy = _currentUserService.Username ?? "System";
            product.ModifiedOn = _dateTimeProvider.UtcNow;

            repo.Update(product);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteProductAsync(int id, CancellationToken cancellationToken = default)
        {
            var repo = _unitOfWork.Repository<Product>();
            var product = await repo.GetByIdAsync(id, cancellationToken);

            if (product == null)
            {
                throw new NotFoundException(nameof(Product), id);
            }

            repo.Delete(product);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
