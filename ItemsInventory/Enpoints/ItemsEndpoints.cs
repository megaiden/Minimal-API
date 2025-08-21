using ItemsInventory.Entities;
using ItemsInventory.DTOs;
using ItemsInventory.Repositories;

namespace ItemsInventory.Endpoints;

public static class ItemsEndpoints
{
    const string GetItemByIdEndpointName = "GetItemById";

    public static RouteGroupBuilder MapItemsEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/items")
                          .WithTags("Items");

        // GET all
        group.MapGet("/", async (IItemsRepository repo) =>
        {
            var items = await repo.GetAllAsync();
            return Results.Ok(items.Select(i => new ItemDto(
                i.Id, i.Name, i.ItemType, i.Price, i.ReleaseDate, i.ImageUri
            )));
        });

        // GET by ID
        group.MapGet("/{id:int}", async (IItemsRepository repo, int id) =>
        {
            var item = await repo.GetItemByIdAsync(id);
            return item is not null
                ? Results.Ok(new ItemDto(item.Id, item.Name, item.ItemType, item.Price, item.ReleaseDate, item.ImageUri))
                : Results.NotFound();
        })
        .WithName(GetItemByIdEndpointName);

        // POST create
        group.MapPost("/", async (IItemsRepository repo, CreateItemDto dto) =>
        {
            var item = new Item
            {
                Name = dto.Name,
                ItemType = dto.ItemType,
                Price = dto.Price,
                ReleaseDate = dto.ReleaseDate,
                ImageUri = dto.ImageUri
            };

            await repo.CreateItemAsync(item);

            return Results.CreatedAtRoute(
                GetItemByIdEndpointName,
                new { id = item.Id },
                new ItemDto(item.Id, item.Name, item.ItemType, item.Price, item.ReleaseDate, item.ImageUri)
            );
        });

        // PUT update
        group.MapPut("/{id:int}", async (IItemsRepository repo, int id, UpdateItemDto dto) =>
        {
            var existing = await repo.GetItemByIdAsync(id);
            if (existing is null) return Results.NotFound();

            existing.Name = dto.Name;
            existing.ItemType = dto.ItemType;
            existing.Price = dto.Price;
            existing.ReleaseDate = dto.ReleaseDate;
            existing.ImageUri = dto.ImageUri;

            await repo.UpdateItemAsync(existing);

            return Results.Ok(new ItemDto(existing.Id, existing.Name, existing.ItemType, existing.Price, existing.ReleaseDate, existing.ImageUri));
        });

        // DELETE
        group.MapDelete("/{id:int}", async (IItemsRepository repo, int id) =>
        {
            var deleted = await repo.DeleteItemAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return group;
    }
}
