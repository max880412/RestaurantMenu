using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Models;

namespace RestaurantMenu.Areas.Identity.Pages.Account.Manage;

[Authorize(Roles=Roles.Admin)]
public class CreateUserModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;

    public CreateUserModel(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    [BindProperty] public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        public string UserName { get; set; } = string.Empty;
        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [Required, DataType(DataType.Password), Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = Roles.Worker;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        if (await _userManager.Users.AnyAsync(u => u.UserName == Input.UserName))
        {
            ModelState.AddModelError(string.Empty, "Usuario ya existe");
            return Page();
        }
        var user = new IdentityUser { UserName = Input.UserName, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, Input.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, Input.Role);
            return RedirectToPage("Users");
        }
        foreach (var e in result.Errors)
            ModelState.AddModelError(string.Empty, e.Description);
        return Page();
    }
}
