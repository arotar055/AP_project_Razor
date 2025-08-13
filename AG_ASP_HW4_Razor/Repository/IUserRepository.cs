using AP_project_Razor.Models;

namespace AP_project_Razor.Repository
{
    public interface IUserRepository
    {
        IQueryable<User> Users { get; }
        Task<User?> GetUserByNameAsync(string login);
        Task AddUserAsync(User user);
        Task SaveChangesAsync();
    }
}