using Domain = AP_project_Razor.Models;
using AP_project_Razor.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AP_project_Razor.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly IAccountService accountService;
        public RegisterModel(IAccountService accountService) => this.accountService = accountService;

        [BindProperty]
        public Domain.RegisterModel Input { get; set; } = new Domain.RegisterModel();

        public IActionResult OnGet() => Page();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            try
            {
                await accountService.RegisterUserAsync(Input);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
            return RedirectToPage("/Account/Login");
        }
    }
}