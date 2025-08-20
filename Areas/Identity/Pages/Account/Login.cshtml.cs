using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace RestaurantMenu.Areas.Identity.Pages.Account;

public class LoginModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;

    public LoginModel(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [BindProperty] public InputModel Input { get; set; } = new();
    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [Required]
        [Display(Name="Usuario")]
        public string UserName { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        [Display(Name="Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Display(Name="Recordarme")] public bool RememberMe { get; set; }
    }

    public void OnGet(string? returnUrl = null) => ReturnUrl = returnUrl ?? Url.Content("~/");

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? Url.Content("~/");
        if (ModelState.IsValid)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.UserName == Input.UserName);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Intento inválido.");
                return Page();
            }
            if (await _userManager.IsLockedOutAsync(user))
            {
                ModelState.AddModelError(string.Empty, "Usuario bloqueado.");
                return Page();
            }
            var result = await _signInManager.PasswordSignInAsync(user, Input.Password, Input.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
                return LocalRedirect(ReturnUrl!);
            if (result.IsLockedOut)
                ModelState.AddModelError(string.Empty, "Usuario bloqueado.");
            else
                ModelState.AddModelError(string.Empty, "Intento inválido.");
        }
        return Page();
    }
}
