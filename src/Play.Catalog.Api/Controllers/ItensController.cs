using Microsoft.AspNetCore.Mvc;

using Play.Catalog.Api.Entities;
using Play.Catalog.Api.Mappers;
using Play.Catalog.Api.Repositories;
using Play.Catalog.Service;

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
        public async Task<ActionResult<IEnumerable<ItemDto>>> GetAsync()
        {
            var itens = (await _itensRepository.GetAllAsync()).Select(item => item.AsDto());

            return Ok(itens);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ItemDto>> GetByIdAsync(Guid id)
        {
            var item = await _itensRepository.GetAsync(id);

            return item is null ? NotFound() : Ok(item.AsDto());
        }

        [HttpPost]
        public async Task<ActionResult<ItemDto>> PostAsync(CreateItemDto createItemDto)
        {
            var item = createItemDto.AsEntity();

            var created = await _itensRepository.CreateAsync(item);

            return created ? CreatedAtAction(nameof(GetByIdAsync), new { id = item.Id }, item)
                           : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync(Guid id, UpdateItemDto updateItemDto)
        {
            var existingItem = await _itensRepository.GetAsync(id);
            if (existingItem is null)
            {
                return NotFound();
            }

            existingItem.Name = updateItemDto.Name;
            existingItem.Description = updateItemDto.Description;
            existingItem.Price = updateItemDto.Price;

            var updated = await _itensRepository.UpdateAsync(existingItem);

            return updated ? NoContent() : BadRequest();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var existingItem = await _itensRepository.GetAsync(id);
            if (existingItem is null)
            {
                return NotFound();
            }

            var deleted = await _itensRepository.DeleteAsync(existingItem);

            return deleted ? NoContent() : NotFound();
        }
    }
}