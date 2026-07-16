using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Application.DTOs;
using Application.Interfaces;

namespace Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ItemService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ItemDto> GetItemByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = await _unitOfWork.Repository<Item>().GetByIdAsync(id, cancellationToken);
            if (item == null)
            {
                throw new NotFoundException(nameof(Item), id);
            }

            return _mapper.Map<ItemDto>(item);
        }

        public Task<IReadOnlyList<ItemDto>> GetItemsByProductIdAsync(int productId, CancellationToken cancellationToken = default)
        {
            var items = _unitOfWork.Repository<Item>()
                .GetQueryable()
                .Where(x => x.ProductId == productId)
                .ToList();

            IReadOnlyList<ItemDto> mapped = _mapper.Map<List<ItemDto>>(items);
            return Task.FromResult(mapped);
        }

        public async Task<ItemDto> CreateItemAsync(CreateItemDto dto, CancellationToken cancellationToken = default)
        {
            var productExists = _unitOfWork.Repository<Product>()
                .GetQueryable()
                .Any(p => p.Id == dto.ProductId);

            if (!productExists)
            {
                throw new NotFoundException(nameof(Product), dto.ProductId);
            }

            var item = _mapper.Map<Item>(dto);
            var createdItem = await _unitOfWork.Repository<Item>().AddAsync(item, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<ItemDto>(createdItem);
        }

        public async Task UpdateItemAsync(int id, UpdateItemDto dto, CancellationToken cancellationToken = default)
        {
            var repo = _unitOfWork.Repository<Item>();
            var item = await repo.GetByIdAsync(id, cancellationToken);

            if (item == null)
            {
                throw new NotFoundException(nameof(Item), id);
            }

            item.Quantity = dto.Quantity;
            repo.Update(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteItemAsync(int id, CancellationToken cancellationToken = default)
        {
            var repo = _unitOfWork.Repository<Item>();
            var item = await repo.GetByIdAsync(id, cancellationToken);

            if (item == null)
            {
                throw new NotFoundException(nameof(Item), id);
            }

            repo.Delete(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
