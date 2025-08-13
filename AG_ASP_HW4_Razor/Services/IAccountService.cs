using AP_project_Razor.Models;

namespace AP_project_Razor.Services
{
    public interface IAccountService
    {
        Task<User?> ValidateUserAsync(LoginModel model);
        Task RegisterUserAsync(RegisterModel model);
    }
}