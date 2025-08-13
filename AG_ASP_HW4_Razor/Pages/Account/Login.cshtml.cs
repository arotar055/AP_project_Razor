using Domain = AP_project_Razor.Models;
using AP_project_Razor.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AP_project_Razor.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly IAccountService accountService;
        public LoginModel(IAccountService accountService) => this.accountService = accountService;

        [BindProperty]
        public Domain.LoginModel Input { get; set; } = new Domain.LoginModel();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            var user = await accountService.ValidateUserAsync(Input);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
                return Page();
            }
            HttpContext.Session.SetString("UserLogin", user.Name!);
            HttpContext.Session.SetInt32("UserId", user.Id);
            return RedirectToPage("/Index");
        }

        public IActionResult OnPostGuest()
        {
            HttpContext.Session.SetString("IsGuest", "true");
            HttpContext.Session.Remove("UserLogin");
            HttpContext.Session.Remove("UserId");
            return RedirectToPage("/Index");
        }
    }
}
