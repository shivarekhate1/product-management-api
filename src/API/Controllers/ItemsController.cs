using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Application.DTOs;
using Application.Interfaces;

namespace API.Controllers
{
    [Authorize]
    [ApiVersion("1.0")]
    public class ItemsController : BaseApiController
    {
        private readonly IItemService _itemService;

        public ItemsController(IItemService itemService)
        {
            _itemService = itemService;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ItemDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var item = await _itemService.GetItemByIdAsync(id, cancellationToken);
            return Ok(item);
        }

        [HttpGet("product/{productId:int}")]
        public async Task<ActionResult<IReadOnlyList<ItemDto>>> GetByProductId(int productId, CancellationToken cancellationToken)
        {
            var items = await _itemService.GetItemsByProductIdAsync(productId, cancellationToken);
            return Ok(items);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ItemDto>> Create([FromBody] CreateItemDto dto, CancellationToken cancellationToken)
        {
            var item = await _itemService.CreateItemAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = item.Id, version = "1.0" }, item);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateItemDto dto, CancellationToken cancellationToken)
        {
            await _itemService.UpdateItemAsync(id, dto, cancellationToken);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _itemService.DeleteItemAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
