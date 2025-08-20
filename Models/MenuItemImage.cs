using System.ComponentModel.DataAnnotations;

namespace RestaurantMenu.Models;

public class MenuItemImage
{
    public int Id { get; set; }
    public int MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }
    [Required]
    public byte[] Data { get; set; } = Array.Empty<byte>();
    [MaxLength(150)]
    public string? ContentType { get; set; }
    public int Order { get; set; }
}
