using System.ComponentModel.DataAnnotations;
using InterlockBlock.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InterlockBlock.Pages;

public class IndexModel(ContactStore contactStore) : PageModel
{
    [BindProperty]
    public ContactForm Contact { get; set; } = new();

    public async Task<IActionResult> OnPostContactAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await contactStore.SaveAsync(new ContactRequest(
            Contact.Name,
            Contact.Email,
            Contact.Phone,
            Contact.ProjectType,
            Contact.Message));

        TempData["ContactSuccess"] = "Thanks for getting in touch. Your enquiry has been received.";
        return RedirectToPage("/Index", pageHandler: null, routeValues: null, fragment: "contact");
    }

    public sealed class ContactForm
    {
        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? ProjectType { get; set; }

        [Required, StringLength(3000, MinimumLength = 10)]
        public string Message { get; set; } = string.Empty;
    }
}
