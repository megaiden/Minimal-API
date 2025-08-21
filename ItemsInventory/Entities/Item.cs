using System.ComponentModel.DataAnnotations;
using ItemsInventory.Enums;

namespace ItemsInventory.Entities;

public class Item
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public required string Name { get; set; }

    [Required]
    public required ItemType ItemType { get; set; }

    [Required]
    [Range(1, 1500)]
    public decimal Price { get; set; }

    public DateTime ReleaseDate { get; set; }

    [Url]
    [StringLength(200)]
    public required string ImageUri { get; set; }
}
