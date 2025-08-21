using System.ComponentModel.DataAnnotations;
using ItemsInventory.Enums;

namespace ItemsInventory.DTOs
{
    // DTO for returning items
    public record ItemDto(
        int Id,
        string Name,
        ItemType ItemType,
        decimal Price,
        DateTime ReleaseDate,
        string ImageUri
    );

    // DTO for creating new items
    public class CreateItemDto
    {
        [Required, StringLength(50)]
        public required string Name { get; set; }

        [Required]
        public required ItemType ItemType { get; set; }

        [Required, Range(1, 1500)]
        public decimal Price { get; set; }

        public DateTime ReleaseDate { get; set; }

        [Required, Url, StringLength(200)]
        public required string ImageUri { get; set; }
    }

    // DTO for updating items
    public class UpdateItemDto : CreateItemDto { }
}