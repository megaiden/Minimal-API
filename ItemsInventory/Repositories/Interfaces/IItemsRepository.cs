using ItemsInventory.Entities;

namespace ItemsInventory.Repositories;

public interface IItemsRepository
{
    Task<IEnumerable<Item>> GetAllAsync();
    Task<Item?> GetItemByIdAsync(int id);
    Task CreateItemAsync(Item item);
    Task UpdateItemAsync(Item updatedItem);
    Task<bool> DeleteItemAsync(int id);
}
