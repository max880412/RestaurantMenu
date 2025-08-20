using System.ComponentModel.DataAnnotations;

namespace RestaurantMenu.Models;

public class MenuItem
{
    public int Id { get; set; }
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsHidden { get; set; }
    public int CategoryId { get; set; }
    public MenuCategory? Category { get; set; }

    // Imagen principal almacenada como bytes
    public byte[]? PrimaryImageData { get; set; }
    public string? PrimaryImageContentType { get; set; }

    // Galería de imágenes
    public List<MenuItemImage> Images { get; set; } = new();
}
