using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InterlockBlock.Pages.Admin;

[AllowAnonymous]
public sealed class IndexModel(IConfiguration configuration) : PageModel
{
    [BindProperty]
    public LoginForm Input { get; set; } = new();

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(configuration["Admin:Username"]) &&
        !string.IsNullOrWhiteSpace(configuration["Admin:Password"]);

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Admin/Reports");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!IsConfigured)
        {
            return Page();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var usernameMatches = MatchesSecret(Input.Username, configuration["Admin:Username"]!);
        var passwordMatches = MatchesSecret(Input.Password, configuration["Admin:Password"]!);
        if (!usernameMatches || !passwordMatches)
        {
            ModelState.AddModelError(string.Empty, "The username or password was not recognized.");
            return Page();
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, Input.Username)],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return RedirectToPage("/Admin/Reports");
    }

    private static bool MatchesSecret(string supplied, string expected)
    {
        var suppliedHash = SHA256.HashData(Encoding.UTF8.GetBytes(supplied));
        var expectedHash = SHA256.HashData(Encoding.UTF8.GetBytes(expected));
        return CryptographicOperations.FixedTimeEquals(suppliedHash, expectedHash);
    }

    public sealed class LoginForm
    {
        [Required, StringLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string Password { get; set; } = string.Empty;
    }
}
