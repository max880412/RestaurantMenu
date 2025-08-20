using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Data;
using RestaurantMenu.Models;

namespace RestaurantMenu.Services;

public class MenuService : IMenuService
{
    private readonly ApplicationDbContext _db;
    public MenuService(ApplicationDbContext db) => _db = db;

    public async Task<List<MenuCategory>> GetRootCategoriesAsync(bool includeHidden = false)
    {
        var query = _db.Categories
            .Include(c => c.Children)
                .ThenInclude(ch => ch.Items)
                    .ThenInclude(i => i.Images)
            .Include(c => c.Items)
                .ThenInclude(i => i.Images)
            .Where(c => c.ParentId == null);
        if (includeHidden)
            query = query.IgnoreQueryFilters();
        var list = await query.OrderBy(c => c.DisplayOrder).ToListAsync();
        if (!includeHidden)
        {
            foreach (var cat in list)
            {
                cat.Items = cat.Items.Where(i => !i.IsHidden).ToList();
            }
        }
        return list;
    }

    public async Task<MenuCategory?> GetCategoryAsync(int id, bool includeHidden = false)
    {
        var query = _db.Categories
            .Include(c => c.Children)
                .ThenInclude(ch => ch.Items)
                    .ThenInclude(i => i.Images)
            .Include(c => c.Items)
                .ThenInclude(i => i.Images)
            .Where(c => c.Id == id);
        if (includeHidden) query = query.IgnoreQueryFilters();
        var cat = await query.FirstOrDefaultAsync();
        if (cat != null && !includeHidden)
        {
            cat.Items = cat.Items.Where(i => !i.IsHidden).ToList();
        }
        return cat;
    }

    public async Task<MenuItem?> GetItemAsync(int id, bool includeHidden = false)
    {
        var query = _db.Items
            .Include(i => i.Images)
            .Where(i => i.Id == id);
        if (!includeHidden)
            query = query.Where(i => !i.IsHidden);
        return await query.FirstOrDefaultAsync();
    }

    public async Task<MenuCategory> SaveCategoryAsync(MenuCategory category)
    {
        if (category.Id == 0)
            _db.Categories.Add(category);
        else
            _db.Categories.Update(category);
        await _db.SaveChangesAsync();
        return category;
    }

    public async Task<MenuItem> SaveItemAsync(MenuItem item)
    {
        if (item.Id == 0) _db.Items.Add(item); else _db.Items.Update(item);
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task HideCategoryAsync(int id, bool hidden)
    {
        var cat = await _db.Categories.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == id);
        if (cat == null) return;
        cat.IsHidden = hidden;
        await _db.SaveChangesAsync();
    }

    public async Task HideItemAsync(int id, bool hidden)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
        if (item == null) return;
        item.IsHidden = hidden;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var cat = await _db.Categories.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == id);
        if (cat == null) return;
        _db.Categories.Remove(cat);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteItemAsync(int id)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
        if (item == null) return;
        _db.Items.Remove(item);
        await _db.SaveChangesAsync();
    }
}
