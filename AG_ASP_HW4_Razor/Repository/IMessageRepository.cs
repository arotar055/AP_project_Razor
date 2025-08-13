using AP_project_Razor.Models;

namespace AP_project_Razor.Repository
{
    public interface IMessageRepository
    {
        IQueryable<Message> Messages { get; }
        Task AddMessageAsync(Message message);
        Task SaveChangesAsync();
    }
}