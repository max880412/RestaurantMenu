using System.ComponentModel.DataAnnotations;

namespace RestaurantMenu.Models;

public class MenuCategory
{
    public int Id { get; set; }
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ParentId { get; set; }
    public MenuCategory? Parent { get; set; }
    public List<MenuCategory> Children { get; set; } = new();
    public List<MenuItem> Items { get; set; } = new();
    public int DisplayOrder { get; set; }
    public bool IsHidden { get; set; }

    // Imagen opcional para mostrar en barras de subcategorías
    public byte[]? ImageData { get; set; }
    public string? ImageContentType { get; set; }
}
