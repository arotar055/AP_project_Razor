using AP_project_Razor.Models;

namespace AP_project_Razor.Services
{
    public interface IMessageService
    {
        Task<List<MessageDto>> GetMessagesAsync();
        Task AddMessageAsync(int userId, string messageText);
    }
}