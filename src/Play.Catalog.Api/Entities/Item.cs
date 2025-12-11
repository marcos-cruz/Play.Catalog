using Play.Common.Entities;

namespace Play.Catalog.Api.Entities
{
    public class Item : IEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = default!;

        public string? Description { get; set; }

        public decimal Price { get; set; } = 0.00M;

        public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.UtcNow;

        public bool Deleted { get; set; } = false;
    }
}