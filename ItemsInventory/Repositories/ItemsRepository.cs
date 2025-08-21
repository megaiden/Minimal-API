using ItemsInventory.Entities;
using ItemsInventory.Enums;

namespace ItemsInventory.Repositories;

public class ItemsRepository : IItemsRepository
{
    private readonly List<Item> _items = new()
    {
        new Item { Id = 1, Name = "Chrono Trigger", ItemType = ItemType.Videogame, Price = 599.99M, ReleaseDate = new(1995,3,11), ImageUri = "https://placehold.co/100" },
        new Item { Id = 2, Name = "SNES", ItemType = ItemType.Console, Price = 299.99M, ReleaseDate = new(1991,08,23), ImageUri = "https://placehold.co/100" },
        new Item { Id = 3, Name = "Sandman", ItemType = ItemType.Comic, Price = 99.99M, ReleaseDate = new(1995,07,27), ImageUri = "https://placehold.co/100" }
    };

    public Task<IEnumerable<Item>> GetAllAsync() =>
        Task.FromResult<IEnumerable<Item>>(_items);

    public Task<Item?> GetItemByIdAsync(int id) =>
        Task.FromResult(_items.FirstOrDefault(x => x.Id == id));

    public Task CreateItemAsync(Item item)
    {
        item.Id = _items.Max(i => i.Id) + 1;
        _items.Add(item);
        return Task.CompletedTask;
    }

    public Task UpdateItemAsync(Item updatedItem)
    {
        var index = _items.FindIndex(i => i.Id == updatedItem.Id);
        if (index != -1)
        {
            _items[index] = updatedItem;
        }
        return Task.CompletedTask;
    }

    public Task<bool> DeleteItemAsync(int id)
    {
        var index = _items.FindIndex(i => i.Id == id);
        if (index == -1) return Task.FromResult(false);

        _items.RemoveAt(index);
        return Task.FromResult(true);
    }
}
