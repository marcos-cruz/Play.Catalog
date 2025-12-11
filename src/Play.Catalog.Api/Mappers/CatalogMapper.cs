using Play.Catalog.Api.Entities;
using Play.Catalog.Service;

namespace Play.Catalog.Api.Mappers
{
    public static class CatalogMapper
    {
        public static ItemDto AsDto(this Item item)
        {
            return new ItemDto(item.Id, item.Name, item.Description, item.Price, item.CreatedDate);
        }

        public static Item AsEntity(this CreateItemDto createItemDto)
        {
            return new Item()
            {
                Id = Guid.NewGuid(),
                Name = createItemDto.Name,
                Description = createItemDto.Description,
                Price = createItemDto.Price,
                CreatedDate = DateTimeOffset.UtcNow
            };
        }
    }
}