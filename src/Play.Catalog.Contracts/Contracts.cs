namespace Play.Catalog.Contracts
{
    /// <summary>
    /// A message indicating that a new item has been created to the catalog.
    /// </summary>
    /// <param name="ItemId">ID that identifies the created item.</param>
    /// <param name="Name">Name of the item created.</param>
    /// <param name="Description">Description of the item created.</param>
    /// <returns>A message indicating that a new item has been created to the catalog.</returns>
    public record CatalogItemCreated(Guid ItemId, string Name, string? Description);

    /// <summary>
    /// A message indicating that a existing item has been updated in the catalog.
    /// </summary>
    /// <param name="ItemId">ID that identifies the updated item.</param>
    /// <param name="Name">Name of the item updated.</param>
    /// <param name="Description">Description of the item updated.</param>
    /// <returns>A message indicating that a new item has been updated in the catalog.</returns>
    public record CatalogItemUpdated(Guid ItemId, string Name, string? Description);

    /// <summary>
    /// A message indicating that an item has been deleted from the catalog.
    /// </summary>
    /// <param name="ItemId">ID that identifies the deleted item.</param>
    /// <returns>A message indicating the item tha was deleted from the catalog.</returns>
    public record CatalogItemDeleted(Guid ItemId);
}