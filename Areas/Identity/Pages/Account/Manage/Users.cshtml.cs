using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Models;

namespace RestaurantMenu.Areas.Identity.Pages.Account.Manage;

[Authorize(Roles=Roles.Admin)]
public class UsersModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;

    public UsersModel(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public List<UserVm> Users { get; set; } = new();

    public class UserVm
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public bool IsLocked { get; set; }
        public bool IsCurrentUser { get; set; }
    }

    public async Task OnGetAsync()
    {
        var currentUserId = _userManager.GetUserId(User);
        var all = await _userManager.Users.ToListAsync();
        foreach (var u in all)
        {
            var roles = await _userManager.GetRolesAsync(u);
            var lockoutEnd = await _userManager.GetLockoutEndDateAsync(u);
            Users.Add(new UserVm
            {
                Id = u.Id,
                UserName = u.UserName ?? string.Empty,
                Roles = roles.ToList(),
                IsLocked = lockoutEnd.HasValue && lockoutEnd.Value.UtcDateTime > DateTime.UtcNow,
                IsCurrentUser = u.Id == currentUserId
            });
        }
    }

    public async Task<IActionResult> OnPostToggleLockAsync(string id)
    {
        var u = await _userManager.FindByIdAsync(id);
        if (u == null) return RedirectToPage();
        var lockoutEnd = await _userManager.GetLockoutEndDateAsync(u);
        if (lockoutEnd.HasValue && lockoutEnd.Value.UtcDateTime > DateTime.UtcNow)
            await _userManager.SetLockoutEndDateAsync(u, DateTimeOffset.UtcNow);
        else
            await _userManager.SetLockoutEndDateAsync(u, DateTimeOffset.UtcNow.AddYears(100));
        return RedirectToPage();
    }
}
