using MassTransit;

using Microsoft.AspNetCore.Authorization;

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
        private readonly IPublishEndpoint _publishEndpoint;

        public ItensController(IRepository<Item> itensRepository, IPublishEndpoint publishEndpoint)
        {
            _itensRepository = itensRepository;
            _publishEndpoint = publishEndpoint;
        }

        [HttpGet]
        [Authorize(Policies.Read)]
        public async Task<ActionResult<PaginatedResponse<ItemDto>>> GetAsync([FromQuery] PaginatedRequest paginatedRequest)
        {
            var paginatedItens = await _itensRepository.GetAllAsync(paginatedRequest);

            var response = paginatedItens.Items.Select(item => item.AsDto())
                                               .ToList();

            var paginatedResponse = new PaginatedResponse<ItemDto>(paginatedRequest.PageNumber, paginatedRequest.PageSize, paginatedItens.TotalCount, response);

            return Ok(paginatedResponse);
        }

        [HttpGet("{id}")]
        [Authorize(Policies.Read)]
        public async Task<ActionResult<ItemDto>> GetByIdAsync(Guid id)
        {
            var item = await _itensRepository.GetByIdAsync(id);

            return item is null ? NotFound() : Ok(item.AsDto());
        }

        [HttpPost]
        [Authorize(Policies.Write)]
        public async Task<ActionResult<ItemDto>> PostAsync(CreateItemDto createItemDto)
        {
            var item = createItemDto.AsEntity();

            var created = await _itensRepository.CreateAsync(item);

            if (created)
            {
                var catalogItemCreated = item.AsCatalogItemCreated();

                await _publishEndpoint.Publish(catalogItemCreated);

                return CreatedAtAction(nameof(GetByIdAsync), new { id = item.Id }, item);
            }

            return BadRequest();
        }

        [HttpPut("{id}")]
        [Authorize(Policies.Write)]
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

                await _publishEndpoint.Publish(catalogItemUpdated);

                return NoContent();
            }

            return BadRequest();
        }

        [HttpDelete("{id}")]
        [Authorize(Policies.Write)]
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

                await _publishEndpoint.Publish(catalogItemDeleted);

                return NoContent();
            }

            return NotFound();
        }
    }
}