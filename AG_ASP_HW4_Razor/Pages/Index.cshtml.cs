using AP_project_Razor.Models;
using AP_project_Razor.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AP_project_Razor.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IMessageService messageService;
        public IndexModel(IMessageService serv) { messageService = serv; }
        public List<MessageDto> Messages { get; private set; } = new();
        [BindProperty] public string NewMessage { get; set; } = string.Empty;
        public string? UserName { get; private set; }
        public bool IsGuest { get; private set; }
        public async Task OnGetAsync()
        {
            UserName = HttpContext.Session.GetString("UserLogin");
            IsGuest = string.IsNullOrEmpty(UserName);
            Messages = await messageService.GetMessagesAsync();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            int? uid = HttpContext.Session.GetInt32("UserId");
            if (uid == null) return RedirectToPage("/Account/Login");
            if (ModelState.IsValid && !string.IsNullOrWhiteSpace(NewMessage))
            {
                await messageService.AddMessageAsync(uid.Value, NewMessage);
            }
            return RedirectToPage();
        }
    }
}