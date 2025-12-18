using Microsoft.AspNetCore.Mvc;

using Play.Catalog.Api.Entities;
using Play.Catalog.Api.Mappers;
using Play.Catalog.Service;
using Play.Common.Repositories;
using Play.Common.Repositories.Requests;
using Play.Common.Repositories.Responses;

namespace Play.Catalog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItensController : ControllerBase
    {
        private readonly IRepository<Item> _itensRepository;

        public ItensController(IRepository<Item> itensRepository)
        {
            _itensRepository = itensRepository;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResponse<ItemDto>>> GetAsync([FromQuery] PaginatedRequest paginatedRequest)
        {
            var paginatedItens = await _itensRepository.GetAllAsync(paginatedRequest);

            var response = paginatedItens.Items.Select(item => item.AsDto())
                                               .ToList();

            var paginatedResponse = new PaginatedResponse<ItemDto>(paginatedRequest.PageNumber, paginatedRequest.PageSize, paginatedItens.TotalCount, response);

            return Ok(paginatedResponse);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ItemDto>> GetByIdAsync(Guid id)
        {
            var item = await _itensRepository.GetByIdAsync(id);

            return item is null ? NotFound() : Ok(item.AsDto());
        }

        [HttpPost]
        public async Task<ActionResult<ItemDto>> PostAsync(CreateItemDto createItemDto)
        {
            var item = createItemDto.AsEntity();

            var created = await _itensRepository.CreateAsync(item);

            if (created)
            {
                var catalogItemCreated = item.AsCatalogItemCreated();

                return CreatedAtAction(nameof(GetByIdAsync), new { id = item.Id }, item);
            }

            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync(Guid id, UpdateItemDto updateItemDto)
        {
            var item = await _itensRepository.GetByIdAsync(id);
            if (item is null)
            {
                return NotFound();
            }

            item.Name = updateItemDto.Name;
            item.Description = updateItemDto.Description;
            item.Price = updateItemDto.Price;

            var updated = await _itensRepository.UpdateAsync(item);

            if (updated)
            {
                var catalogItemUpdated = item.AsCatalogItemUpdated();

                return NoContent();
            }

            return BadRequest();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var item = await _itensRepository.GetByIdAsync(id);
            if (item is null)
            {
                return NotFound();
            }

            item.Deleted = true;

            var deleted = await _itensRepository.UpdateAsync(item);

            if (deleted)
            {
                var catalogItemDeleted = item.AsCatalogItemDeleted();

                return NoContent();
            }

            return NotFound();
        }
    }
}