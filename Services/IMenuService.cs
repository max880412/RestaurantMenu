using RestaurantMenu.Models;

namespace RestaurantMenu.Services;

public interface IMenuService
{
    Task<List<MenuCategory>> GetRootCategoriesAsync(bool includeHidden = false);
    Task<MenuCategory?> GetCategoryAsync(int id, bool includeHidden = false);
    Task<MenuItem?> GetItemAsync(int id, bool includeHidden = false);
    Task<MenuCategory> SaveCategoryAsync(MenuCategory category);
    Task<MenuItem> SaveItemAsync(MenuItem item);
    Task HideCategoryAsync(int id, bool hidden);
    Task HideItemAsync(int id, bool hidden);
    Task DeleteCategoryAsync(int id);
    Task DeleteItemAsync(int id);
}
